namespace CargoTrack.DTO.DTOs.PriceDtos
{
    public class UpdateAdditionalServicePriceDto
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
