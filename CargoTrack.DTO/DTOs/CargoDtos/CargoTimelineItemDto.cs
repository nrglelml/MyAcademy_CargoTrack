using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    public class CargoTimelineItemDto //herkese açık takip sayfası için
    {
        public CargoStatus Status { get; set; }
        public DateTime Date { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
