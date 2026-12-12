using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DataAccess.Repositories.CargoPrices
{
    public interface ICargoPriceRepo : IRepository<CargoPrice>
    {
        // Mesafe tipi ve teslimat tipine uyan aktif fiyat/SLA kuralı
        Task<CargoPrice?> GetActiveRuleAsync(DistanceType distanceType, DeliveryType deliveryType);
    }
}
