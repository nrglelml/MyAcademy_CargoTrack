using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.CargoPrices
{
    public class CargoPriceRepo(AppDbContext context) : GenericRepository<CargoPrice>(context), ICargoPriceRepo
    {
        public async Task<CargoPrice?> GetActiveRuleAsync(DistanceType distanceType, DeliveryType deliveryType)
            => await Table.AsNoTracking()
                          .FirstOrDefaultAsync(p => p.IsActive
                                                 && p.DistanceType == distanceType
                                                 && p.DeliveryType == deliveryType);
    }
}
