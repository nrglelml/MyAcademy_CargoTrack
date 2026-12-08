using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    public class CargoRepo : GenericRepository<Cargo>, ICargoRepo
    {
        public CargoRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Cargo?> GetByTrackCodeWithDetailsAsync(string trackCode)
        {
            return await _context.Cargos
                .AsNoTracking()
                .Include(c => c.Sender)
                .Include(c => c.Receiver)
                .Include(c => c.OriginBranch).ThenInclude(b => b.City)
                .Include(c => c.DestinationBranch).ThenInclude(b => b.City)
                .FirstOrDefaultAsync(c => c.TrackCode == trackCode);
        }
    }
}
