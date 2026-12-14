using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Branches
{
    public interface IBranchRepo:IRepository<Branch>
    {
        Task<List<Branch>> GetAllWithCityAsync();
        Task<Branch?> GetByIdWithCityAsync(Guid id);
        Task<PagedResult<Branch>> GetPagedWithCityAsync(string? search, Guid? cityId, int pageNumber, int pageSize);
    }
}
