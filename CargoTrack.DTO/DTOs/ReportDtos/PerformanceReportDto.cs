using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.ReportDtos
{
    public class PerformanceReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DayCount { get; set; }

        // Rapor 1: en fazla kargo gönderen ve en fazla teslimat yapan şube (dönemde hiç yoksa null)
        public BranchReportRowDto? TopSendingBranch { get; set; }
        public BranchReportRowDto? TopDeliveringBranch { get; set; }

        // Rapor 2: şubelere göre günlük işlem hacmi ve teslimat başarı oranı (hacme göre azalan)
        public List<BranchReportRowDto> Branches { get; set; } = [];

        // Rapor 3: en fazla geciken kargoya sahip şubeler (gecikmesi olanlar, çoktan aza)
        public List<BranchReportRowDto> MostDelayedBranches { get; set; } = [];

        // Rapor 4: personel bazında teslimat, başarısız teslimat ve günlük işlem sayısı
        public List<EmployeeReportRowDto> Employees { get; set; } = [];

        // Rapor 5: genel teslimat göstergeleri
        public DeliverySummaryDto Summary { get; set; } = new();
    }

    public class BranchReportRowDto
    {
        public Guid BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;

        public int Accepted { get; set; }
        public int Delivered { get; set; }
        public int Returned { get; set; }
        public int MovementCount { get; set; }
        public decimal DailyVolume { get; set; }      // hareket sayısı / gün
        public decimal? SuccessRate { get; set; }     // teslim / (teslim + iade); ikisi de yoksa null

        public int LateDelivered { get; set; }        // dönemde geç teslim edilen
        public int CurrentlyDelayed { get; set; }     // şu an gecikmede
        public int TotalDelayed => LateDelivered + CurrentlyDelayed;
    }

    public class EmployeeReportRowDto
    {
        public Guid EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public EmployeePosition Position { get; set; }
        public string WorkplaceName { get; set; } = string.Empty;

        public int Deliveries { get; set; }
        public int FailedDeliveries { get; set; }
        public int MovementCount { get; set; }
        public decimal DailyMovements { get; set; }   // hareket sayısı / gün
        public decimal? SuccessRate { get; set; }     // teslim / (teslim + başarısız)
    }

    public class DeliverySummaryDto
    {
        public int Delivered { get; set; }
        public int Returned { get; set; }
        public decimal? AverageDeliveryDays { get; set; }  // kabulden teslime ortalama gün
        public decimal? OnTimeRate { get; set; }           // zamanında teslim / teslim
        public decimal? ReturnRate { get; set; }           // iade / (teslim + iade)
    }
}
