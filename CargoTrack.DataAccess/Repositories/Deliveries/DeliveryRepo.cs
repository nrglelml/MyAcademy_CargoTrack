using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Deliveries
{
    public class DeliveryRepo(AppDbContext context) : GenericRepository<Delivery>(context), IDeliveryRepo
    {
        public async Task<Delivery?> GetByCargoIdAsync(Guid cargoId)
            => await Table.AsNoTracking()
                          .Include(d => d.Employee).ThenInclude(e => e.AppUser)
                          .FirstOrDefaultAsync(d => d.CargoId == cargoId);
    }
}
