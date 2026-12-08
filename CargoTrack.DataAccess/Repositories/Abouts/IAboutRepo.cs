using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Abouts
{
    public interface IAboutRepo:IRepository<About>
    {
        Task<About> GetFirstAsync();
    }
}
