using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Cargos;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.Repositories.CargoMovements;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.DTO.DTOs.DashboardDtos;
using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Entities.Enums;
using Mapster;

namespace CargoTrack.Business.Services.Dashboards
{
    public class DashboardService(
          ICargoRepo _cargoRepo,
          ICargoMovementRepo _movementRepo,
          IBranchRepo _branchRepo,
          IEmployeeRepo _employeeRepo,
          ICargoAccessGuardService _accessGuard,
          ICurrentUserService _currentUser) : IDashboardService
    {
        private const int BusiestBranchCount = 5;
        private const int RecentMovementCount = 10;
        private const int BusiestBranchPeriodDays = 30;
        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            if (!_currentUser.IsInRole(RoleNames.Admin))
                throw new ForbiddenException();

            var today = DateTime.Today;
            var stats = await _cargoRepo.GetStatisticsAsync(null, today);

            return new AdminDashboardDto
            {
                TotalCargos = stats.Total,
                ActiveCargos = stats.Active,
                DelayedCargos = stats.Delayed,
                ProblemCargos = stats.Problems,
                AcceptedToday = stats.AcceptedToday,
                DeliveredToday = stats.DeliveredToday,
                DeliveryRate = Percent(stats.Delivered, stats.Delivered + stats.Returned),
                OnTimeRate = Percent(stats.DeliveredOnTime, stats.Delivered),

                ActiveBranchCount = await _branchRepo.CountAsync(b => b.IsActive),
                ActiveEmployeeCount = await _employeeRepo.CountAsync(e => e.IsActive),

                Last7Days = await GetLast7DaysAsync(null, today),
                StatusDistribution = await GetStatusDistributionAsync(null),
                BusiestBranches = (await _cargoRepo.GetBusiestBranchesAsync(today.AddDays(-BusiestBranchPeriodDays), BusiestBranchCount))
                    .Select(b => new BusyBranchDto
                    {
                        BranchId = b.BranchId,
                        BranchName = b.BranchName,
                        CityName = b.CityName,
                        CargoCount = b.Count
                    })
                    .ToList()
            };
        }

        public async Task<ManagerDashboardDto> GetManagerDashboardAsync(Guid? branchId)
        {
            var (scopeBranchId, customerId) = await _accessGuard.GetListScopeAsync(branchId);
            if (customerId is not null)
                throw new ForbiddenException();

            if (scopeBranchId is not { } b)
                return new ManagerDashboardDto { RequiresBranchSelection = true };

            var branch = await _branchRepo.GetByIdAsync(b)
                         ?? throw new NotFoundException("Şube bulunamadı.");

            var today = DateTime.Today;
            var stats = await _cargoRepo.GetStatisticsAsync(b, today);
            var recent = await _movementRepo.GetRecentAsync(b, RecentMovementCount);

            return new ManagerDashboardDto
            {
                BranchId = b,
                BranchName = branch.Name,

                AcceptedToday = stats.AcceptedToday,
                ArrivedToday = await _movementRepo.CountAsync(m =>
                    m.BranchId == b &&
                    m.ToStatus == CargoStatus.AtDestinationBranch &&
                    m.MovementDate >= today),
                OutForDelivery = await _cargoRepo.CountAsync(c =>
                    c.DestinationBranchId == b && c.CargoStatus == CargoStatus.OutForDelivery),
                DeliveredToday = stats.DeliveredToday,
                DelayedCargos = stats.Delayed,
                ProblemCargos = stats.Problems,
                ActiveCargos = stats.Active,

                StatusDistribution = await GetStatusDistributionAsync(b),
                RecentMovements = recent.Adapt<List<RecentMovementDto>>()
            };
        }

        public async Task<UserDashboardSummaryDto> GetUserSummaryAsync()
        {
            var customerId = await _currentUser.GetCustomerIdAsync()
                             ?? throw new ForbiddenException("Hesabınıza bağlı bir müşteri kaydı bulunamadı.");

            var stats = await _cargoRepo.GetCustomerStatisticsAsync(customerId);
            var next = await _cargoRepo.GetNextIncomingAsync(customerId);

            return new UserDashboardSummaryDto
            {
                ActiveSent = stats.ActiveSent,
                ActiveIncoming = stats.ActiveIncoming,
                Completed = stats.Completed,
                NextDelivery = next?.Adapt<ResultCargoDto>()
            };
        }
        private async Task<List<DailyCountDto>> GetLast7DaysAsync(Guid? branchId, DateTime today)
        {
            var from = today.AddDays(-6);
            var counts = (await _cargoRepo.CountShipmentsPerDayAsync(branchId, from))
                .ToDictionary(d => d.Day.Date, d => d.Count);

            return Enumerable.Range(0, 7)
                .Select(i => from.AddDays(i))
                .Select(day => new DailyCountDto { Date = day, Count = counts.GetValueOrDefault(day) })
                .ToList();
        }

        // Tüm durumlar akış sırasıyla döner; kargosu olmayan durum 0 olarak gelir
        private async Task<List<StatusCountDto>> GetStatusDistributionAsync(Guid? branchId)
        {
            var counts = (await _cargoRepo.CountByStatusAsync(branchId))
                .ToDictionary(s => s.Status, s => s.Count);

            return Enum.GetValues<CargoStatus>()
                .Select(status => new StatusCountDto { Status = status, Count = counts.GetValueOrDefault(status) })
                .ToList();
        }

        private static decimal? Percent(int part, int total)
            => total == 0 ? null : Math.Round(part * 100m / total, 1);
    }
}