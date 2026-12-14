using CargoTrack.DTO.DTOs.EmployeeDtos;

namespace CargoTrack.Business.Services.Employees
{
    public interface IEmployeeService
    {
        Task<List<ResultEmployeeDto>> GetAllAsync();
        Task<UpdateEmployeeDto> GetByIdAsync(Guid id);

        // pozisyon şube müdürü ise kullanıcıya manager rolü de verilir
        Task CreateAsync(CreateEmployeeDto dto);

        // pozisyon değişirse manager rolü eklenir-kaldırılır
        Task UpdateAsync(UpdateEmployeeDto dto);

        // soft delete; manager rolü de kaldırılır
        Task DeleteAsync(Guid id);
    }
}
