using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.DTO.DTOs.TransferCenterDtos;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.WebUI.Areas.Manager.Models
{
    public class ManagerCargoDetailViewModel
    {
        public CargoDetailDto Cargo { get; set; } = new();

        // Hareket girişinde seçilebilecek durumlar (geçiş kurallarına göre)
        public IReadOnlyList<CargoStatus> AllowedStatuses { get; set; } = [];
        public List<ResultTransferCenterDto> TransferCenters { get; set; } = [];

        public bool CanDeliver => Cargo.CargoStatus == CargoStatus.OutForDelivery;
    }
}
