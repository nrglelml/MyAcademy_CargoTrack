namespace CargoTrack.DTO.DTOs.DashboardDtos
{
    public class ManagerDashboardDto
    {
        // Admin şube seçmeden açarsa sayaçlar boş gelir ve şube seçmesi istenir
        public bool RequiresBranchSelection { get; set; }
        public Guid? BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;

        public int AcceptedToday { get; set; }     // bugün şubeden kabul edilen
        public int ArrivedToday { get; set; }      // bugün şubeye ulaşan
        public int OutForDelivery { get; set; }    // şu an dağıtımda
        public int DeliveredToday { get; set; }    // bugün teslim edilen
        public int DelayedCargos { get; set; }
        public int ProblemCargos { get; set; }
        public int ActiveCargos { get; set; }

        public List<StatusCountDto> StatusDistribution { get; set; } = [];
        public List<RecentMovementDto> RecentMovements { get; set; } = [];
    }
}
