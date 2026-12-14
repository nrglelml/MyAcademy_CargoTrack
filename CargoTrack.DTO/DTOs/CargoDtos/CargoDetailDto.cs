using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    public class CargoDetailDto //giriş yapmış kullanıcının kargo detay ekranı
    {
        public Guid Id { get; set; }
        public string TrackCode { get; set; } = string.Empty;
        public CargoStatus CargoStatus { get; set; }
        public CargoType CargoType { get; set; }
        public DeliveryType DeliveryType { get; set; }
        public AdditionalService AdditionalServices { get; set; }

        // Ölçü ve fiyat
        public decimal Weight { get; set; }
        public decimal Width { get; set; }
        public decimal Length { get; set; }
        public decimal Height { get; set; }
        public decimal Desi { get; set; }
        public decimal ChargeableWeight { get; set; }
        public decimal Price { get; set; }

        // Taraflar
        public string SenderFullName { get; set; } = string.Empty;
        public string SenderPhoneNumber { get; set; } = string.Empty;
        public string ReceiverFullName { get; set; } = string.Empty;
        public string ReceiverPhoneNumber { get; set; } = string.Empty;
        public string ReceiverAddress { get; set; } = string.Empty;
        public string? Note { get; set; }

        // Şubeler ve konum
        public Guid OriginBranchId { get; set; }
        public string OriginBranchName { get; set; } = string.Empty;
        public string OriginCityName { get; set; } = string.Empty;
        public Guid DestinationBranchId { get; set; }
        public string DestinationBranchName { get; set; } = string.Empty;
        public string DestinationCityName { get; set; } = string.Empty;
        public string CurrentLocationName { get; set; } = string.Empty;

        // Tarihler / SLA
        public DateTime ShipmentDate { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public bool IsDelayed { get; set; }
        public int FailedDeliveryAttempts { get; set; }

        // Teslimat
        public string? ReceivedByName { get; set; }
        public string? DeliveredByName { get; set; }
        public string? DeliveryCode { get; set; }
        public List<CargoMovementDto> Movements { get; set; } = [];
        public List<DeliveryExceptionDto> DeliveryExceptions { get; set; } = [];
    }
}