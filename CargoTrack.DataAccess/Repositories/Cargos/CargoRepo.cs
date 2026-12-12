using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    public class CargoRepo(AppDbContext context) : GenericRepository<Cargo>(context), ICargoRepo
    {
       
        public async Task<Cargo?> GetByTrackCodeWithDetailsAsync(string trackCode)
        {
            return await _context.Cargos
                .AsNoTracking()
                .Include(c => c.Sender)
                .Include(c => c.Receiver)
                .Include(c => c.OriginBranch).ThenInclude(b => b.City)
                .Include(c => c.DestinationBranch).ThenInclude(b => b.City)
                 .Include(c => c.Movements.OrderByDescending(m => m.MovementDate)).ThenInclude(m => m.Branch)
                .Include(c => c.Movements).ThenInclude(m => m.TransferCenter)
                .FirstOrDefaultAsync(c => c.TrackCode == trackCode);
        }

        public async Task<Cargo?> GetDetailByIdAsync(Guid id)
        {
            return await Table
                 .AsNoTracking()
                 .AsSplitQuery()
                 .Include(c => c.Sender)
                 .Include(c => c.Receiver)
                 .Include(c => c.OriginBranch).ThenInclude(b => b.City)
                 .Include(c => c.DestinationBranch).ThenInclude(b => b.City)
                 .Include(c => c.CurrentBranch)
                 .Include(c => c.CurrentTransferCenter)
                 .Include(c => c.Movements.OrderByDescending(m => m.MovementDate)).ThenInclude(m => m.Branch)
                 .Include(c => c.Movements).ThenInclude(m => m.TransferCenter)
                 .Include(c => c.Movements).ThenInclude(m => m.PerformedByUser)
                 .Include(c => c.Delivery).ThenInclude(d => d!.Employee).ThenInclude(e => e.AppUser)
                 .Include(c => c.DeliveryExceptions.OrderBy(d => d.AttemptNumber))
                 .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> TrackCodeExistsAsync(string trackCode)
        {
            // Silinmiş kargolar dahil; takip numarası hiçbir zaman tekrar kullanılmamalı
            return await Table.IgnoreQueryFilters().AnyAsync(c => c.TrackCode == trackCode);
        }
    }
}
