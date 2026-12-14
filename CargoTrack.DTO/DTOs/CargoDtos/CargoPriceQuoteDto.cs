using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    // CargoPricingService sonucu: kırılımlı fiyat ve tahmini teslim tarihi
    public class CargoPriceQuoteDto
    {
        public decimal Desi { get; set; }
        public decimal ChargeableWeight { get; set; }
        public DistanceType DistanceType { get; set; }

        public decimal BasePrice { get; set; }
        public decimal ExtraWeightPrice { get; set; }
        public decimal AdditionalServicesPrice { get; set; }
        public decimal TotalPrice { get; set; }

        public int EstimatedDeliveryDays { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
    }
}