using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.TransferCenters
{
    public class TransferCenterRepo(AppDbContext context) : GenericRepository<TransferCenter>(context), ITransferCenterRepo
    {
        public async Task<List<TransferCenter>> GetAllWithCityAsync()
        {
            return await Table
                .AsNoTracking()
                .Include(x => x.City)
                .OrderBy(t=>t.Name)
                .ToListAsync();
        }
    }
}
