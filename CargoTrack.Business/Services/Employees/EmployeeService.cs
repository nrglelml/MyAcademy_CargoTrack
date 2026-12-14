using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.EmployeeDtos;
using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Mapster;
using Microsoft.AspNetCore.Identity;

namespace CargoTrack.Business.Services.Employees
{
    public class EmployeeService(IEmployeeRepo _employeeRepo,
                                 UserManager<AppUser> _userManager,
                                 IAuditLogService _auditLogService,
                                 IUnitOfWork _unitOfWork) : IEmployeeService
    {
        public async Task<List<ResultEmployeeDto>> GetAllAsync()
        {
            var employees = await _employeeRepo.GetAllWithDetailsAsync();
            return employees.Adapt<List<ResultEmployeeDto>>();
        }

        public async Task<UpdateEmployeeDto> GetByIdAsync(Guid id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id)
                           ?? throw new NotFoundException("Personel", id);
            return employee.Adapt<UpdateEmployeeDto>();
        }

        public async Task CreateAsync(CreateEmployeeDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.AppUserId.ToString())
                       ?? throw new NotFoundException("Kullanıcı", dto.AppUserId);

            await EnsureSingleManagerAsync(dto.Position, dto.BranchId, user.Id);

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                // AppUserId unique daha önce silinmiş bir kaydı varsa o geri açılır
                var employee = await _employeeRepo.GetByAppUserIdIncludingDeletedAsync(user.Id);
                if (employee is { IsDeleted: false })
                    throw new BusinessRuleException($"{user.FirstName} {user.LastName} zaten personel olarak kayıtlı.");

                if (employee is null)
                {
                    employee = new Employee { AppUserId = user.Id };
                    await _employeeRepo.AddAsync(employee);
                }

                employee.IsDeleted = false;
                employee.IsActive = true;
                employee.Position = dto.Position;
                employee.HireDate = dto.HireDate;
                employee.BranchId = dto.BranchId;
                employee.TransferCenterId = dto.TransferCenterId;

                await _auditLogService.LogAsync(AuditActionType.Create, nameof(Employee), employee.Id,
                    $"{user.UserName} personel olarak eklendi.",
                    newValues: new { dto.Position, dto.BranchId, dto.TransferCenterId });

                await _unitOfWork.SaveChangesAsync();
                await SyncManagerRoleAsync(user, dto.Position == EmployeePosition.Manager);
            });
        }

        public async Task UpdateAsync(UpdateEmployeeDto dto)
        {
            var employee = await _employeeRepo.GetByIdAsync(dto.Id)
                           ?? throw new NotFoundException("Personel", dto.Id);

            var user = await _userManager.FindByIdAsync(employee.AppUserId.ToString())
                       ?? throw new NotFoundException("Kullanıcı", employee.AppUserId);

            if (dto.IsActive)
                await EnsureSingleManagerAsync(dto.Position, dto.BranchId, user.Id);

            var oldValues = new { employee.Position, employee.BranchId, employee.TransferCenterId, employee.IsActive };

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                dto.Adapt(employee);

                await _auditLogService.LogAsync(AuditActionType.Update, nameof(Employee), employee.Id,
                    $"{user.UserName} personel bilgileri güncellendi.",
                    oldValues: oldValues,
                    newValues: new { dto.Position, dto.BranchId, dto.TransferCenterId, dto.IsActive });

                await _unitOfWork.SaveChangesAsync();

                // Pasif personel yönetici olarak işlem yapamaz
                await SyncManagerRoleAsync(user, dto.IsActive && dto.Position == EmployeePosition.Manager);
            });
        }

        public async Task DeleteAsync(Guid id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id)
                           ?? throw new NotFoundException("Personel", id);

            var user = await _userManager.FindByIdAsync(employee.AppUserId.ToString());

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                _employeeRepo.Remove(employee); // soft delete; teslimat geçmişi korunur

                await _auditLogService.LogAsync(AuditActionType.Delete, nameof(Employee), employee.Id,
                    $"{user?.UserName} personel kaydı silindi.");

                await _unitOfWork.SaveChangesAsync();

                if (user is not null)
                    await SyncManagerRoleAsync(user, isManager: false);
            });
        }

        // Bir şubenin yalnızca bir aktif müdürü olabilir
        private async Task EnsureSingleManagerAsync(EmployeePosition position, Guid? branchId, Guid appUserId)
        {
            if (position != EmployeePosition.Manager || branchId is null)
                return;

            var hasOtherManager = await _employeeRepo.AnyAsync(e =>
                e.BranchId == branchId &&
                e.Position == EmployeePosition.Manager &&
                e.IsActive &&
                e.AppUserId != appUserId);

            if (hasOtherManager)
                throw new BusinessRuleException("Bu şubenin zaten aktif bir müdürü var. Önce mevcut müdürün pozisyonunu değiştirin.");
        }

        // Pozisyon ile Identity rolünü senkron tutar
        private async Task SyncManagerRoleAsync(AppUser user, bool isManager)
        {
            var hasRole = await _userManager.IsInRoleAsync(user, RoleNames.Manager);

            if (isManager && !hasRole)
                await _userManager.AddToRoleAsync(user, RoleNames.Manager);
            else if (!isManager && hasRole)
                await _userManager.RemoveFromRoleAsync(user, RoleNames.Manager);
        }
    }
}
