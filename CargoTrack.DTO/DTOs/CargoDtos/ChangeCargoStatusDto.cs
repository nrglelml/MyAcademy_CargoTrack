using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    // Manager'ın hareket girişi. Teslim Edildi / Teslim Edilemedi bununla değil, kendi akışlarıyla yapılır.
    public class ChangeCargoStatusDto
    {
        public Guid CargoId { get; set; }
        public CargoStatus NewStatus { get; set; }

        // Yalnızca "Transfer Merkezinde" durumu için zorunlu
        public Guid? TransferCenterId { get; set; }

        public string? Description { get; set; }
    }
}