using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Employees
{
    public class EmployeeRepo(AppDbContext context) : GenericRepository<Employee>(context), IEmployeeRepo
    {
        public async Task<List<Employee>> GetAllWithDetailsAsync()
        {
            return await Table
                .AsNoTracking()
                .Include(x => x.AppUser)
                .Include(x => x.Branch).ThenInclude(b=> b!.City)
                .Include(x => x.TransferCenter).ThenInclude(t=> t!.City)
                .OrderBy(x=>x.AppUser.FirstName)
                .ToListAsync();
        }

        public async Task<Employee?> GetByAppUserIdAsync(Guid appUserId)
        {
            return await Table
               .AsNoTracking()
               .Include(x => x.Branch)
               .Include(x => x.TransferCenter)
               .FirstOrDefaultAsync(e => e.AppUserId == appUserId);
        }

        // Silinmiş kayıtlar dahil (AppUserId benzersiz olduğu için aynı kullanıcı yeniden personel yapılırken
        // eski kayıt geri açılır). Takip edilen kayıt döner.
        public async Task<Employee?> GetByAppUserIdIncludingDeletedAsync(Guid appUserId)
        {
            return await Table
         .IgnoreQueryFilters()
         .FirstOrDefaultAsync(e => e.AppUserId == appUserId);
        }
    }
}
