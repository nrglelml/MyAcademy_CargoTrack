namespace CargoTrack.DTO.DTOs.ReportDtos
{
    // Rapor dönemi (query string'den bağlanır). Boş bırakılırsa son 30 gün (bugün dahil).
    public class ReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
