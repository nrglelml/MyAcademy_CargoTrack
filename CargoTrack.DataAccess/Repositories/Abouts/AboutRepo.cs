using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Abouts
{
    public class AboutRepo(AppDbContext context) : GenericRepository<About>(context), IAboutRepo
    {
       
        public async Task<About?> GetFirstAsync()
            => await Table.AsNoTracking().FirstOrDefaultAsync();
        
    }
}
