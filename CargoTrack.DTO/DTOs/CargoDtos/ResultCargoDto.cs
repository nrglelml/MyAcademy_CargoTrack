using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    public class ResultCargoDto
    {
        public Guid Id { get; set; }
        public string TrackCode { get; set; } = string.Empty;
        public CargoStatus CargoStatus { get; set; }
        public DeliveryType DeliveryType { get; set; }

        public string SenderFullName { get; set; } = string.Empty;
        public string ReceiverFullName { get; set; } = string.Empty;
        public string OriginBranchName { get; set; } = string.Empty;
        public string DestinationBranchName { get; set; } = string.Empty;

        public DateTime ShipmentDate { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public decimal Price { get; set; }
        public bool IsDelayed { get; set; }
    }
}