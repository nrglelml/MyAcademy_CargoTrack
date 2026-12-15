using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.Entity.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Reports
{
    public class ReportRepo(AppDbContext _context) : IReportRepo
    {
        public async Task<List<BranchPerformance>> GetBranchPerformanceAsync(DateTime from, DateTime to, DateTime today)
        {
            var cargos = _context.Cargos.AsNoTracking();
            var movements = _context.CargoMovements.AsNoTracking();

            // Her sayaç ayrı bir GROUP BY sorgusu; sonuçlar şube Id'sine göre bellekte birleştirilir
            var accepted = await cargos
                .Where(c => c.ShipmentDate >= from && c.ShipmentDate < to)
                .GroupBy(c => c.OriginBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            var deliveredInPeriod = cargos.Where(c =>
                c.CargoStatus == CargoStatus.Delivered && c.DeliveredDate >= from && c.DeliveredDate < to);

            var delivered = await deliveredInPeriod
                .GroupBy(c => c.DestinationBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            var lateDelivered = await deliveredInPeriod
                .Where(c => c.DeliveredDate!.Value.Date > c.EstimatedDeliveryDate.Date)
                .GroupBy(c => c.DestinationBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            // İade tarihi kargoda tutulmadığı için "Göndericiye İade Edildi" hareketinin tarihine bakılır
            var returned = await movements
                .Where(m => m.ToStatus == CargoStatus.ReturnedToSender && m.MovementDate >= from && m.MovementDate < to)
                .GroupBy(m => m.Cargo.DestinationBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            var delayed = await cargos
                .Where(CargoPredicates.IsDelayed(today))
                .GroupBy(c => c.DestinationBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            var movementCounts = await movements
                .Where(m => m.BranchId != null && m.MovementDate >= from && m.MovementDate < to)
                .GroupBy(m => m.BranchId!.Value)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            // Silinmemiş tüm şubeler listelenir (işlemi olmayan şube de 0 ile görünsün)
            var branches = await _context.Branches
                .AsNoTracking()
                .Include(b => b.City)
                .OrderBy(b => b.Name)
                .ToListAsync();

            return branches.Select(b => new BranchPerformance(
                    b.Id,
                    b.Name,
                    b.City.Name,
                    accepted.GetValueOrDefault(b.Id),
                    delivered.GetValueOrDefault(b.Id),
                    returned.GetValueOrDefault(b.Id),
                    lateDelivered.GetValueOrDefault(b.Id),
                    delayed.GetValueOrDefault(b.Id),
                    movementCounts.GetValueOrDefault(b.Id)))
                .ToList();
        }

        public async Task<List<EmployeePerformance>> GetEmployeePerformanceAsync(DateTime from, DateTime to)
        {
            var deliveries = await _context.Deliveries
                .AsNoTracking()
                .Where(d => d.DeliveredAt >= from && d.DeliveredAt < to)
                .GroupBy(d => d.EmployeeId)
                .Select(g => new { EmployeeId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EmployeeId, x => x.Count);

            var failed = await _context.DeliveryExceptions
                .AsNoTracking()
                .Where(d => d.OccurredAt >= from && d.OccurredAt < to)
                .GroupBy(d => d.EmployeeId)
                .Select(g => new { EmployeeId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EmployeeId, x => x.Count);

            // Hareketler kullanıcıya (AppUser) bağlı; personel kaydına AppUserId ile eşlenir
            var movementsByUser = await _context.CargoMovements
                .AsNoTracking()
                .Where(m => m.MovementDate >= from && m.MovementDate < to)
                .GroupBy(m => m.PerformedByUserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            var employees = await _context.Employees
                .AsNoTracking()
                .Include(e => e.AppUser)
                .Include(e => e.Branch)
                .Include(e => e.TransferCenter)
                .ToListAsync();

            return employees.Select(e => new EmployeePerformance(
                    e.Id,
                    $"{e.AppUser.FirstName} {e.AppUser.LastName}",
                    e.Position,
                    e.Branch?.Name ?? e.TransferCenter?.Name ?? "-",
                    deliveries.GetValueOrDefault(e.Id),
                    failed.GetValueOrDefault(e.Id),
                    movementsByUser.GetValueOrDefault(e.AppUserId)))
                .ToList();
        }

        public async Task<DeliveryPerformance> GetDeliveryPerformanceAsync(DateTime from, DateTime to)
        {
            var delivered = _context.Cargos
                .AsNoTracking()
                .Where(c => c.CargoStatus == CargoStatus.Delivered && c.DeliveredDate >= from && c.DeliveredDate < to);

            // Kabulden teslime geçen süre (dakika → saat); SQL Server'da DATEDIFF ile hesaplanır
            var averageMinutes = await delivered
                .Select(c => (double?)EF.Functions.DateDiffMinute(c.ShipmentDate, c.DeliveredDate!.Value))
                .AverageAsync();

            return new DeliveryPerformance(
                Delivered: await delivered.CountAsync(),
                DeliveredOnTime: await delivered.CountAsync(c => c.DeliveredDate!.Value.Date <= c.EstimatedDeliveryDate.Date),
                Returned: await _context.CargoMovements
                    .AsNoTracking()
                    .CountAsync(m => m.ToStatus == CargoStatus.ReturnedToSender && m.MovementDate >= from && m.MovementDate < to),
                AverageDeliveryHours: averageMinutes / 60);
        }
    }
}
