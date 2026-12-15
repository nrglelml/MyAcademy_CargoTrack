using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Repositories.Reports;
using CargoTrack.DTO.DTOs.ReportDtos;
using CargoTrack.Entity.Constants;

namespace CargoTrack.Business.Services.Reports
{
    public class ReportService(IReportRepo _reportRepo, ICurrentUserService _currentUser) : IReportService
    {
        private const int DefaultPeriodDays = 30;
        private const int MaxPeriodDays = 366;
        private const int DelayedBranchCount = 5;

        public async Task<PerformanceReportDto> GetPerformanceReportAsync(ReportFilterDto filter)
        {
            if (!_currentUser.IsInRole(RoleNames.Admin)) //yalnızca admin
                throw new ForbiddenException();

            var today = DateTime.Today;
            var endDate = (filter.EndDate ?? today).Date;
            var startDate = (filter.StartDate ?? endDate.AddDays(-(DefaultPeriodDays - 1))).Date;

            if (startDate > endDate)
                throw new BusinessRuleException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");

            var dayCount = (endDate - startDate).Days + 1;
            if (dayCount > MaxPeriodDays)
                throw new BusinessRuleException($"Rapor dönemi en fazla {MaxPeriodDays} gün olabilir.");

            // Sorgularda bitiş günü dahil: [startDate, endDate + 1 gün)
            var from = startDate;
            var to = endDate.AddDays(1);

            var branchRows = (await _reportRepo.GetBranchPerformanceAsync(from, to, today))
                .Select(b => new BranchReportRowDto
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName,
                    CityName = b.CityName,
                    Accepted = b.Accepted,
                    Delivered = b.Delivered,
                    Returned = b.Returned,
                    MovementCount = b.MovementCount,
                    DailyVolume = PerDay(b.MovementCount, dayCount),
                    SuccessRate = Percent(b.Delivered, b.Delivered + b.Returned),
                    LateDelivered = b.LateDelivered,
                    CurrentlyDelayed = b.CurrentlyDelayed
                })
                .ToList();

            var employeeRows = (await _reportRepo.GetEmployeePerformanceAsync(from, to))
                .Select(e => new EmployeeReportRowDto
                {
                    EmployeeId = e.EmployeeId,
                    FullName = e.FullName,
                    Position = e.Position,
                    WorkplaceName = e.WorkplaceName,
                    Deliveries = e.Deliveries,
                    FailedDeliveries = e.FailedDeliveries,
                    MovementCount = e.MovementCount,
                    DailyMovements = PerDay(e.MovementCount, dayCount),
                    SuccessRate = Percent(e.Deliveries, e.Deliveries + e.FailedDeliveries)
                })
                .OrderByDescending(e => e.Deliveries)
                .ThenByDescending(e => e.MovementCount)
                .ToList();

            var delivery = await _reportRepo.GetDeliveryPerformanceAsync(from, to);

            return new PerformanceReportDto
            {
                StartDate = startDate,
                EndDate = endDate,
                DayCount = dayCount,

                TopSendingBranch = branchRows.Where(b => b.Accepted > 0).MaxBy(b => b.Accepted),
                TopDeliveringBranch = branchRows.Where(b => b.Delivered > 0).MaxBy(b => b.Delivered),

                Branches = branchRows.OrderByDescending(b => b.MovementCount).ThenBy(b => b.BranchName).ToList(),

                MostDelayedBranches = branchRows
                    .Where(b => b.TotalDelayed > 0)
                    .OrderByDescending(b => b.TotalDelayed)
                    .Take(DelayedBranchCount)
                    .ToList(),

                Employees = employeeRows,

                Summary = new DeliverySummaryDto
                {
                    Delivered = delivery.Delivered,
                    Returned = delivery.Returned,
                    AverageDeliveryDays = delivery.AverageDeliveryHours is { } hours
                        ? Math.Round((decimal)hours / 24, 1)
                        : null,
                    OnTimeRate = Percent(delivery.DeliveredOnTime, delivery.Delivered),
                    ReturnRate = Percent(delivery.Returned, delivery.Delivered + delivery.Returned)
                }
            };
        }

        private static decimal PerDay(int count, int dayCount)
            => Math.Round((decimal)count / dayCount, 1);

        private static decimal? Percent(int part, int total)
            => total == 0 ? null : Math.Round(part * 100m / total, 1);
    }
}
