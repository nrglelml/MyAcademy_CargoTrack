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
            {
                cargos = cargos.Where(c => c.EstimatedDeliveryDate < query.Today
                                        && c.CargoStatus != CargoStatus.Delivered
                                        && c.CargoStatus != CargoStatus.ReturnedToSender);
            }
            if (query.OnlyProblems)
            {
                cargos = cargos.Where(c =>
                    c.CargoStatus == CargoStatus.DeliveryFailed ||
                    c.CargoStatus == CargoStatus.ReturnInProgress ||
                    (c.EstimatedDeliveryDate < query.Today &&
                     c.CargoStatus != CargoStatus.Delivered &&
                     c.CargoStatus != CargoStatus.ReturnedToSender));
            }

            if (query.Completed is { } completed)
            {
                cargos = completed
                    ? cargos.Where(c => c.CargoStatus == CargoStatus.Delivered || c.CargoStatus == CargoStatus.ReturnedToSender)
                    : cargos.Where(c => c.CargoStatus != CargoStatus.Delivered && c.CargoStatus != CargoStatus.ReturnedToSender);
            }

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
        public async Task<bool> TrackCodeExistsAsync(string trackCode)
        {
            // Silinmiş kargolar dahil; takip numarası hiçbir zaman tekrar kullanılmamalı
            return await Table.IgnoreQueryFilters().AnyAsync(c => c.TrackCode == trackCode);
        }
    }
}
