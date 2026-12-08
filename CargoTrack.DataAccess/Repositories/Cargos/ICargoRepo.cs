using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    public interface ICargoRepo : IRepository<Cargo>
    {
        Task<Cargo?> GetByTrackCodeWithDetailsAsync(string trackCode);
    }
}
