using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Branches
{
    public class BranchRepo : GenericRepository<Branch>, IBranchRepo
    {
        public BranchRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Branch>> GetAllWithCityAsync()
        {
            return await _context.Branches
               .AsNoTracking()
               .Include(b => b.City)
               .OrderBy(b => b.Name)
               .ToListAsync();
        }
    }
}
