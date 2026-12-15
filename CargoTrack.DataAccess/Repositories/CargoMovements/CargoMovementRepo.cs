using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.CargoMovements
{
    public class CargoMovementRepo(AppDbContext context) : GenericRepository<CargoMovement>(context), ICargoMovementRepo
    {
        public async Task<List<CargoMovement>> GetByCargoIdAsync(Guid cargoId)
        {
           return await Table
                .AsNoTracking()
                .Include(m => m.Branch)
                .Include(m => m.TransferCenter)
                .Include(m => m.PerformedByUser)
                .Where(m => m.CargoId == cargoId)
                .OrderBy(m => m.MovementDate)
                .ToListAsync();
        }
        //  hareket geçmişi değiştirilemez ve silinemez
        public override void Update(CargoMovement entity)
            => throw new InvalidOperationException("Kargo hareket kayıtları güncellenemez.");

        public override void Remove(CargoMovement entity)
            => throw new InvalidOperationException("Kargo hareket kayıtları silinemez.");

        public async Task<List<CargoMovement>> GetRecentAsync(Guid? branchId, int take)
        {
            var movements = Table.AsNoTracking();
            if (branchId is { } b)
                movements = movements.Where(m => m.BranchId == b);

            return await movements
                .Include(m => m.Cargo)
                .Include(m => m.Branch)
                .Include(m => m.TransferCenter)
                .Include(m => m.PerformedByUser)
                .OrderByDescending(m => m.MovementDate)
                .Take(take)
                .ToListAsync();
        }
    }
}
