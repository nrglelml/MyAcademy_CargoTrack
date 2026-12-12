using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Branches
{
    public interface IBranchRepo:IRepository<Branch>
    {
        Task<List<Branch>> GetAllWithCityAsync();
        Task<Branch?> GetByIdWithCityAsync(Guid id);
    }
}
