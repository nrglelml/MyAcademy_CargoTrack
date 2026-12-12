using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.DeliveryExceptions
{
    public interface IDeliveryExceptionRepo : IRepository<DeliveryException>
    {
        Task<List<DeliveryException>> GetByCargoIdAsync(Guid cargoId);
    }
}
