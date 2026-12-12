using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Branches
{
    public class BranchRepo(AppDbContext context) : GenericRepository<Branch>(context), IBranchRepo
    {
        
        public async Task<List<Branch>> GetAllWithCityAsync()
        {
            return await _context.Branches
               .AsNoTracking()
               .Include(b => b.City)
               .OrderBy(b => b.Name)
               .ToListAsync();
        }

        public async Task<Branch?> GetByIdWithCityAsync(Guid id)
        {
            return await Table
          .AsNoTracking()
          .Include(b => b.City)
          .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
