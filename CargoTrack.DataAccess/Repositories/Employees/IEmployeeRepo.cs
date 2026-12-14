using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Employees
{
    public interface IEmployeeRepo:IRepository<Employee>
    {
        //Giriş yapan kullanıcının personel kaydı (Manager'ın şubesini bulmak için)
        Task<Employee?> GetByAppUserIdAsync(Guid appUserId);
        Task<List<Employee>> GetAllWithDetailsAsync();
        Task<Employee?> GetByAppUserIdIncludingDeletedAsync(Guid appUserId);
    }
}
