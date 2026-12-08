using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Abouts
{
    public class AboutRepo:GenericRepository<About>,IAboutRepo
    {
        private readonly AppDbContext _context;
        public AboutRepo(AppDbContext context):base(context)
        {
            _context = context;
        }

        public async Task<About?> GetFirstAsync()
        {
            return await _context.Set<About>().FirstOrDefaultAsync();
        }
    }
}
