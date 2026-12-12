using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.TransferCenters
{
    public interface ITransferCenterRepo:IRepository<TransferCenter>
    {
        Task<List<TransferCenter>> GetAllWithCityAsync();
    }
}
