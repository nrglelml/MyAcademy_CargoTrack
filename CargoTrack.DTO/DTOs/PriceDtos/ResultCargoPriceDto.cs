using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.PriceDtos
{
    public class ResultCargoPriceDto
    {
        public Guid Id { get; set; }
        public DistanceType DistanceType { get; set; }
        public DeliveryType DeliveryType { get; set; }
        public decimal BasePrice { get; set; }
        public decimal IncludedWeight { get; set; }
        public decimal PricePerExtraKg { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public bool IsActive { get; set; }
    }
}
