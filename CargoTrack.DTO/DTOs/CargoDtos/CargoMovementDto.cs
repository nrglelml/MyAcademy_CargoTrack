using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    public class CargoMovementDto //giriş yapmış kullanıcı için
    {
        public CargoStatus? FromStatus { get; set; }
        public CargoStatus ToStatus { get; set; }
        public DateTime MovementDate { get; set; }
        public string? Description { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string PerformedByName { get; set; } = string.Empty;
    }
}   