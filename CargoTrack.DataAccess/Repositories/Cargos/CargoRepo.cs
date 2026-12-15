using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    public class CargoRepo(AppDbContext context) : GenericRepository<Cargo>(context), ICargoRepo
    {
        public async Task<List<StatusCount>> CountByStatusAsync(Guid? branchId)
        {
            var cargos = Table.AsNoTracking();
            if (branchId is { } b)
                cargos = cargos.Where(c => c.OriginBranchId == b || c.DestinationBranchId == b);

            return await cargos
                .GroupBy(c => c.CargoStatus)
                .Select(g => new StatusCount(g.Key, g.Count()))
                .ToListAsync();
        }

        public async Task<List<DailyCount>> CountShipmentsPerDayAsync(Guid? branchId, DateTime from)
        {
            var cargos = Table.AsNoTracking().Where(c => c.ShipmentDate >= from);
            if (branchId is { } b)
                cargos = cargos.Where(c => c.OriginBranchId == b);

            return await cargos
                .GroupBy(c => c.ShipmentDate.Date)
                .Select(g => new DailyCount(g.Key, g.Count()))
                .ToListAsync();
        }

        public async Task<List<BranchCount>> GetBusiestBranchesAsync(DateTime from, int take)
        {
            // Şubenin iş yükü = o şubeden çıkan + o şubeye gelen kargolar.
            var recent = Table.AsNoTracking().Where(c => c.ShipmentDate >= from);

            var outgoing = await recent.GroupBy(c => c.OriginBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() }).ToListAsync();
            var incoming = await recent.GroupBy(c => c.DestinationBranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Count() }).ToListAsync();

            var top = outgoing.Concat(incoming)
                .GroupBy(x => x.BranchId)
                .Select(g => new { BranchId = g.Key, Count = g.Sum(x => x.Count) })
                .OrderByDescending(x => x.Count)
                .Take(take)
                .ToList();

            var ids = top.Select(x => x.BranchId).ToList();
            var branches = await _context.Set<Branch>()
                .AsNoTracking()
                .Include(b => b.City)
                .Where(b => ids.Contains(b.Id))
                .ToDictionaryAsync(b => b.Id);

            return top
                .Where(x => branches.ContainsKey(x.BranchId))
                .Select(x => new BranchCount(x.BranchId, branches[x.BranchId].Name, branches[x.BranchId].City.Name, x.Count))
                .ToList();
        }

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

        public async Task<CustomerCargoStatistics> GetCustomerStatisticsAsync(Guid customerId)
        {
            var cargos = Table.AsNoTracking().Where(c => c.SenderId == customerId || c.ReceiverId == customerId);
            var active = cargos.Where(CargoPredicates.IsActive);

            return new CustomerCargoStatistics(
                ActiveSent: await active.CountAsync(c => c.SenderId == customerId),
                ActiveIncoming: await active.CountAsync(c => c.ReceiverId == customerId),
                Completed: await cargos.CountAsync(CargoPredicates.IsFinished));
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


        public async Task<Cargo?> GetNextIncomingAsync(Guid customerId)
        {
            // Müşteriye gelen, süreci devam eden ve tahmini teslimi en yakın kargo
            return await Table
                .AsNoTracking()
                .Include(c => c.Sender)
                .Include(c => c.Receiver)
                .Include(c => c.OriginBranch)
                .Include(c => c.DestinationBranch)
                .Where(c => c.ReceiverId == customerId)
                .Where(CargoPredicates.IsActive)
                .OrderBy(c => c.EstimatedDeliveryDate)
                .FirstOrDefaultAsync();
        }

        public async Task<PagedResult<Cargo>> GetPagedListAsync(CargoListQuery query)
        {
            IQueryable<Cargo> cargos = Table
                .AsNoTracking()
                .Include(c => c.Sender)
                .Include(c => c.Receiver)
                .Include(c => c.OriginBranch)
                .Include(c => c.DestinationBranch);

            // Şube + yön
            if (query.BranchId is { } branchId)
            {
                cargos = query.Direction switch
                {
                    CargoDirection.Outgoing => cargos.Where(c => c.OriginBranchId == branchId),
                    CargoDirection.Incoming => cargos.Where(c => c.DestinationBranchId == branchId),
                    _ => cargos.Where(c => c.OriginBranchId == branchId || c.DestinationBranchId == branchId)
                };
            }

            // Müşteri (gönderdiği veya aldığı)
            if (query.CustomerId is { } customerId)
            {
                cargos = query.Direction switch
                {
                    CargoDirection.Outgoing => cargos.Where(c => c.SenderId == customerId),
                    CargoDirection.Incoming => cargos.Where(c => c.ReceiverId == customerId),
                    _ => cargos.Where(c => c.SenderId == customerId || c.ReceiverId == customerId)
                };
            }

            if (query.Statuses.Count > 0)
            {
                cargos = cargos.Where(c => query.Statuses.Contains(c.CargoStatus));
            }

            if (query.OnlyDelayed)
                cargos = cargos.Where(CargoPredicates.IsDelayed(query.Today));

            if (query.OnlyProblems)
                cargos = cargos.Where(CargoPredicates.IsProblem(query.Today));

            if (query.Completed is { } completed)
                cargos = cargos.Where(completed ? CargoPredicates.IsFinished : CargoPredicates.IsActive);

            // Takip no, ad-soyad veya telefon ile arama
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                cargos = cargos.Where(c =>
                    c.TrackCode.Contains(search) ||
                    (c.Sender.FirstName + " " + c.Sender.LastName).Contains(search) ||
                    (c.Receiver.FirstName + " " + c.Receiver.LastName).Contains(search) ||
                    c.Sender.PhoneNumber.Contains(search) ||
                    c.Receiver.PhoneNumber.Contains(search));
            }

            return await cargos
                .OrderByDescending(c => c.ShipmentDate)
                .ToPagedResultAsync(query.PageNumber, query.PageSize);
        }

        public async Task<PagedResult<Cargo>> GetQueueAsync(Expression<Func<Cargo, bool>> predicate, int take)
        {
            return await Table
                .AsNoTracking()
                .Include(c => c.Sender)
                .Include(c => c.Receiver)
                .Include(c => c.OriginBranch)
                .Include(c => c.DestinationBranch)
                .Where(predicate)
                .OrderBy(c => c.EstimatedDeliveryDate) // en acil olan önce
                .ToPagedResultAsync(1, take);
        }

        public async Task<CargoStatistics> GetStatisticsAsync(Guid? branchId, DateTime today)
        {
            // Şube verilirse o şubeden çıkan veya o şubeye gelen kargolar
            var cargos = Table.AsNoTracking();
            if (branchId is { } b)
                cargos = cargos.Where(c => c.OriginBranchId == b || c.DestinationBranchId == b);

            var delivered = cargos.Where(c => c.CargoStatus == CargoStatus.Delivered);

            // Bugün kabul edilen: şube için yalnızca o şubeden çıkanlar
            var accepted = branchId is { } origin
                ? Table.AsNoTracking().Where(c => c.OriginBranchId == origin)
                : Table.AsNoTracking();

            return new CargoStatistics(
                Total: await cargos.CountAsync(),
                Active: await cargos.CountAsync(CargoPredicates.IsActive),
                Delayed: await cargos.CountAsync(CargoPredicates.IsDelayed(today)),
                Problems: await cargos.CountAsync(CargoPredicates.IsProblem(today)),
                Delivered: await delivered.CountAsync(),
                DeliveredOnTime: await delivered.CountAsync(c => c.DeliveredDate!.Value.Date <= c.EstimatedDeliveryDate.Date),
                Returned: await cargos.CountAsync(c => c.CargoStatus == CargoStatus.ReturnedToSender),
                AcceptedToday: await accepted.CountAsync(c => c.ShipmentDate >= today),
                DeliveredToday: await delivered.CountAsync(c => c.DeliveredDate >= today));
        }

        public async Task<bool> TrackCodeExistsAsync(string trackCode)
        {
            // Silinmiş kargolar dahil; takip numarası hiçbir zaman tekrar kullanılmamalı
            return await Table.IgnoreQueryFilters().AnyAsync(c => c.TrackCode == trackCode);
        }
    }
}
