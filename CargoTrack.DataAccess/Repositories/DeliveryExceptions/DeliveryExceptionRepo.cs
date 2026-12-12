using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CargoTrack.DataAccess.Repositories.DeliveryExceptions
{
    public class DeliveryExceptionRepo(AppDbContext context) : GenericRepository<DeliveryException>(context), IDeliveryExceptionRepo
    {
        public async Task<List<DeliveryException>> GetByCargoIdAsync(Guid cargoId)
            => await Table.AsNoTracking()
                          .Include(d => d.Employee).ThenInclude(e => e.AppUser)
                          .Where(d => d.CargoId == cargoId)
                          .OrderBy(d => d.AttemptNumber)
                          .ToListAsync();
    }
}
