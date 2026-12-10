using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    /// Ücret = BasePrice + max(0, ChargeableWeight - IncludedWeight) × PricePerExtraKg + ek hizmetler
  
    public class CargoPrice : BaseEntity
    {
        public DistanceType DistanceType { get; set; }
        public DeliveryType DeliveryType { get; set; }
        public decimal BasePrice { get; set; }
        public decimal IncludedWeight { get; set; }    // Baz fiyata dahil kg/desi
        public decimal PricePerExtraKg { get; set; }
        public int EstimatedDeliveryDays { get; set; } // SLA
        public bool IsActive { get; set; } = true;
    }
}
