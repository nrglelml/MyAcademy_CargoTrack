using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.AdditionalServicePrices
{
    public class AdditionalServicePriceRepo(AppDbContext context) : GenericRepository<AdditionalServicePrice>(context), IAdditionalServicePriceRepo
    {
        public async Task<List<AdditionalServicePrice>> GetActiveAsync()
            => await Table.AsNoTracking().Where(p => p.IsActive).ToListAsync();
    }
}
