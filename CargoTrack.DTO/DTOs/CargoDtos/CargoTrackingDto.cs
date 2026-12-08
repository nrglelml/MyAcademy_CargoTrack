using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    /// <summary>Giriş gerektirmeyen takip ekranı için; kişisel veriler maskelenir.</summary>
    public class CargoTrackingDto
    {
        public string TrackCode { get; set; } = string.Empty;
        public CargoStatus CargoStatus { get; set; }
        public CargoType CargoType { get; set; }
        public DateTime ShipmentDate { get; set; }
        public DateTime EstimatedArrivalDate { get; set; }
        public double Weight { get; set; }

        public string OriginBranchName { get; set; } = string.Empty;
        public string OriginBranchCityName { get; set; } = string.Empty;
        public string DestinationBranchName { get; set; } = string.Empty;
        public string DestinationBranchCityName { get; set; } = string.Empty;

        public string MaskedSenderName { get; set; } = string.Empty;
        public string MaskedReceiverName { get; set; } = string.Empty;
    }
}
