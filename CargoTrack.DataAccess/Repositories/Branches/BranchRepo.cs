using CargoTrack.DataAccess.Common;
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

        // Ad veya şehir adına göre arama, şehre göre filtre, sayfalı

        public async Task<PagedResult<Branch>> GetPagedWithCityAsync(string? search, Guid? cityId, int pageNumber, int pageSize)
        {
            IQueryable<Branch> branches = Table.AsNoTracking().Include(b => b.City);

            if (cityId is { } id)
                branches = branches.Where(b => b.CityId == id);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                branches = branches.Where(b => b.Name.Contains(term) || b.City.Name.Contains(term));
            }

            return await branches
                .OrderBy(b => b.City.Name).ThenBy(b => b.Name)
                .ToPagedResultAsync(pageNumber, pageSize);
        }
    }
}
