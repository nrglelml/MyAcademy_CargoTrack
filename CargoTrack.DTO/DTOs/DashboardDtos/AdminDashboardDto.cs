namespace CargoTrack.DTO.DTOs.DashboardDtos
{
    public class AdminDashboardDto
    {
        public int TotalCargos { get; set; }
        public int ActiveCargos { get; set; }
        public int DelayedCargos { get; set; }
        public int ProblemCargos { get; set; }
        public int AcceptedToday { get; set; }
        public int DeliveredToday { get; set; }

        // Tamamlanan kargolar içinde teslim edilenlerin oranı (iade edilenler başarısız sayılır); tamamlanan yoksa null
        public decimal? DeliveryRate { get; set; }

        // Teslim edilenler içinde tahmini tarihinde veya önce teslim edilenlerin oranı; teslim edilen yoksa null
        public decimal? OnTimeRate { get; set; }

        public int ActiveBranchCount { get; set; }
        public int ActiveEmployeeCount { get; set; }

        public List<DailyCountDto> Last7Days { get; set; } = [];
        public List<StatusCountDto> StatusDistribution { get; set; } = [];
        public List<BusyBranchDto> BusiestBranches { get; set; } = [];
    }
}
