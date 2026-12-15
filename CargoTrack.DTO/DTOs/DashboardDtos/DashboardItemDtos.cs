using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.DashboardDtos
{
    public class DailyCountDto
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
    }

    public class StatusCountDto
    {
        public CargoStatus Status { get; set; }
        public int Count { get; set; }
    }

    public class BusyBranchDto
    {
        public Guid BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public int CargoCount { get; set; }
    }

    public class RecentMovementDto
    {
        public Guid CargoId { get; set; }
        public string TrackCode { get; set; } = string.Empty;
        public CargoStatus ToStatus { get; set; }
        public DateTime MovementDate { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string PerformedByName { get; set; } = string.Empty;
    }
}
