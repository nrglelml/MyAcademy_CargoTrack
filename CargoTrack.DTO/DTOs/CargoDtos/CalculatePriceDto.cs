using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    //Fiyat hesaplamak için gereken bilgiler. CreateCargoDto da bunu genişletir.
    public class CalculatePriceDto
    {
        public Guid OriginBranchId { get; set; }
        public Guid DestinationBranchId { get; set; }

        public decimal Weight { get; set; } // kg
        public decimal Width { get; set; }  // cm
        public decimal Length { get; set; } // cm
        public decimal Height { get; set; } // cm

        public DeliveryType DeliveryType { get; set; } = DeliveryType.Standard;

        // Formda checkbox listesi olarak gelir; serviste [Flags] değere birleştirilir
        public List<AdditionalService> AdditionalServices { get; set; } = [];
    }
}