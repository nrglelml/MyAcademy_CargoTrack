using CargoTrack.DTO.DTOs.UserDtos;
using Microsoft.AspNetCore.Identity;

namespace CargoTrack.Business.Services.Users
{
    public interface IUserService
    {
        Task<IdentityResult> RegisterAsync(RegisterUserDto registerUserDto);
        Task<List<ResultUserDto>> GetAllWithRolesAsync();
        Task<(string FullName, List<RoleAssignDto> Roles)> GetRoleAssignmentsAsync(Guid userId);
     
        Task AssignRolesAsync(List<RoleAssignDto> roleAssignments, Guid? managerBranchId);

        // Rol atama ekranında şube listesinin varsayılan seçimi için
        Task<Guid?> GetManagedBranchIdAsync(Guid userId);
    }
}
