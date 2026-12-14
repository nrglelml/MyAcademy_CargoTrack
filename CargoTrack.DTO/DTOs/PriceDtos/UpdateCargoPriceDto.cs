namespace CargoTrack.DTO.DTOs.PriceDtos
{
    // Mesafe tipi ve teslimat tipi değiştirilemez, yalnızca değerler güncellenir
    public class UpdateCargoPriceDto
    {
        public Guid Id { get; set; }
        public decimal BasePrice { get; set; }
        public decimal IncludedWeight { get; set; }
        public decimal PricePerExtraKg { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public bool IsActive { get; set; }
    }
}
