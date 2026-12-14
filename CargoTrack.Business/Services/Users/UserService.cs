using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.DataAccess.Repositories.Customers;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.UserDtos;
using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.Business.Services.Users
{
    public class UserService(UserManager<AppUser> _userManager,
                         RoleManager<AppRole> _roleManager,
                         ICustomerRepo _customerRepo,
                         IEmployeeRepo _employeeRepo,
                         IAuditLogService _auditLogService,
                         IUnitOfWork _unitOfWork) : IUserService
    {
        private const string DefaultRole = "User";

        /// Kullanıcı + User rolü + Customer kaydı tek transaction içinde oluşturulur.
        /// Aynı telefonla daha önce kargo almış/göndermiş bir müşteri varsa yeni kayıt açılmaz,
        /// o kayıt bu hesaba bağlanır; böylece eski kargoları da "Kargolarım"da görünür.

        public async Task<IdentityResult> RegisterAsync(RegisterUserDto registerUserDto)
        {
            var phoneNumber = registerUserDto.PhoneNumber!.Trim();

            var existingCustomer = await _customerRepo.GetByPhoneNumberAsync(phoneNumber);
            if (existingCustomer?.AppUserId is not null)
            {
                throw new BusinessRuleException("Bu telefon numarası başka bir hesaba bağlı.");
            }

            var result = IdentityResult.Success;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var user = registerUserDto.Adapt<AppUser>();
                user.PhoneNumber = phoneNumber;

                result = await _userManager.CreateAsync(user, registerUserDto.Password!);
                if (!result.Succeeded)
                    return; // Hiçbir şey yazılmadı; hatalar forma döner

                var roleResult = await _userManager.AddToRoleAsync(user, RoleNames.User);
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException("Kullanıcıya rol atanamadı."); // transaction geri alınır

                if (existingCustomer is not null)
                {
                    // Takip edilen kopyayı çekip hesaba bağla
                    var customer = await _customerRepo.GetByIdAsync(existingCustomer.Id);
                    customer!.AppUserId = user.Id;
                    customer.Email ??= user.Email;
                }
                else
                {
                    await _customerRepo.AddAsync(new Customer
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        PhoneNumber = phoneNumber,
                        Email = user.Email,
                        AppUserId = user.Id
                    });
                }

                await _unitOfWork.SaveChangesAsync();
            });

            return result;
        }

        public async Task<List<ResultUserDto>> GetAllWithRolesAsync()
        {
            var users = await _userManager.Users.AsNoTracking().ToListAsync();
            var result = new List<ResultUserDto>(users.Count);

            foreach (var user in users)
            {
                var dto = user.Adapt<ResultUserDto>();
                dto.Roles = await _userManager.GetRolesAsync(user);
                result.Add(dto);
            }

            return result;
        }

        public async Task<(string FullName, List<RoleAssignDto> Roles)> GetRoleAssignmentsAsync(Guid userId)
        {
            var user = await FindUserOrThrowAsync(userId);
            var roles = await _roleManager.Roles.AsNoTracking().ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            var roleAssignments = roles.Select(role => new RoleAssignDto
            {
                UserId = user.Id,
                RoleId = role.Id,
                RoleName = role.Name!,
                RoleExist = userRoles.Contains(role.Name!)
            }).ToList();

            return (string.Join(" ", user.FirstName, user.LastName), roleAssignments);
        }

        public async Task AssignRolesAsync(List<RoleAssignDto> roleAssignments, Guid? managerBranchId)
        {
            if (roleAssignments is null || roleAssignments.Count == 0)
                return;

            var user = await FindUserOrThrowAsync(roleAssignments[0].UserId);
            var currentRoles = await _userManager.GetRolesAsync(user);

            var rolesToAdd = roleAssignments
                .Where(r => r.RoleExist && !currentRoles.Contains(r.RoleName))
                .Select(r => r.RoleName)
                .ToList();

            var rolesToRemove = roleAssignments
                .Where(r => !r.RoleExist && currentRoles.Contains(r.RoleName))
                .Select(r => r.RoleName)
                .ToList();

            var willBeManager = roleAssignments.Any(r => r.RoleName == RoleNames.Manager && r.RoleExist);
            var employee = await _employeeRepo.GetByAppUserIdIncludingDeletedAsync(user.Id);

            if (willBeManager)
            {
                // Şube seçilmediyse mevcut şubesi kullanılır; hiç şubesi yoksa hata
                managerBranchId ??= employee is { IsDeleted: false } ? employee.BranchId : null;
                if (managerBranchId is null)
                    throw new BusinessRuleException("Manager rolü için bir şube seçilmelidir.");

                var hasOtherManager = await _employeeRepo.AnyAsync(e =>
                    e.BranchId == managerBranchId &&
                    e.Position == EmployeePosition.Manager &&
                    e.IsActive &&
                    e.AppUserId != user.Id);
                if (hasOtherManager)
                    throw new BusinessRuleException("Seçilen şubenin zaten aktif bir müdürü var.");
            }

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _userManager.AddToRolesAsync(user, rolesToAdd);
                await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

                if (willBeManager)
                {
                    // Personel kaydı yoksa oluşturulur, silinmişse geri açılır
                    if (employee is null)
                    {
                        employee = new Employee { AppUserId = user.Id, HireDate = DateTime.Today };
                        await _employeeRepo.AddAsync(employee);
                    }

                    employee.IsDeleted = false;
                    employee.IsActive = true;
                    employee.Position = EmployeePosition.Manager;
                    employee.BranchId = managerBranchId;
                    employee.TransferCenterId = null;
                }
                else if (rolesToRemove.Contains(RoleNames.Manager) && employee is { IsDeleted: false })
                {
                    // Müdürlükten alınan kişi aynı şubede gişe personeli olarak kalır
                    employee.Position = EmployeePosition.Clerk;
                }

                if (rolesToAdd.Count > 0 || rolesToRemove.Count > 0)
                {
                    await _auditLogService.LogAsync(AuditActionType.Update, nameof(AppUser), user.Id,
                        $"{user.UserName} kullanıcısının rolleri güncellendi.",
                        oldValues: new { Roles = currentRoles },
                        newValues: new { Added = rolesToAdd, Removed = rolesToRemove, ManagerBranchId = willBeManager ? managerBranchId : null });
                }

                await _unitOfWork.SaveChangesAsync();
            });
        }
        public async Task<Guid?> GetManagedBranchIdAsync(Guid userId)
        {
            var employee = await _employeeRepo.GetByAppUserIdAsync(userId);
            return employee?.BranchId;
        }
        private async Task<AppUser> FindUserOrThrowAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null)
            {

                throw new NotFoundException("Kullanıcı", userId);
            }
            return user;
        }
    }
}
