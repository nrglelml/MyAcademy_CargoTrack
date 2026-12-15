using CargoTrack.DTO.DTOs.CargoDtos;

namespace CargoTrack.DTO.DTOs.DashboardDtos
{
    // Kargolarım sayfasının üstündeki özet kartları
    public class UserDashboardSummaryDto
    {
        public int ActiveSent { get; set; }       // yolda olan gönderdiklerim
        public int ActiveIncoming { get; set; }   // yolda olan bana gelenler
        public int Completed { get; set; }        // teslim edilen / iade edilen

        // Bana gelen ve tahmini teslimi en yakın kargo; yoksa null
        public ResultCargoDto? NextDelivery { get; set; }
    }
}
