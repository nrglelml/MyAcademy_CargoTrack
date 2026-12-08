using CargoTrack.DTO.DTOs.UserDtos;
using CargoTrack.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CargoTrack.Business.Services.Users
{
    public class UserService(UserManager<AppUser> _userManager,
                              RoleManager<AppRole> _roleManager) : IUserService
    {
        private const string DefaultRole = "User";

        public async Task<IdentityResult> RegisterAsync(RegisterUserDto registerUserDto)
        {
            var user = registerUserDto.Adapt<AppUser>();

            var result = await _userManager.CreateAsync(user, registerUserDto.Password!);
            if (!result.Succeeded)
                return result;

            return await _userManager.AddToRoleAsync(user, DefaultRole);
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

        public async Task AssignRolesAsync(List<RoleAssignDto> roleAssignments)
        {
            if (roleAssignments is null || roleAssignments.Count == 0)
                return;

            var user = await FindUserOrThrowAsync(roleAssignments[0].UserId);
            var currentRoles = await _userManager.GetRolesAsync(user);

            var rolesToAdd = roleAssignments
                .Where(r => r.RoleExist && !currentRoles.Contains(r.RoleName))
                .Select(r => r.RoleName);

            var rolesToRemove = roleAssignments
                .Where(r => !r.RoleExist && currentRoles.Contains(r.RoleName))
                .Select(r => r.RoleName);

            await _userManager.AddToRolesAsync(user, rolesToAdd);
            await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        }

        private async Task<AppUser> FindUserOrThrowAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null)
            {
            
                throw new ValidationException("Kullanıcı bulunamadı.");
            }
            return user;
        }
    }
}
