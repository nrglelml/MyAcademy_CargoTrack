using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.PriceDtos
{
    public class ResultAdditionalServicePriceDto
    {
        public Guid Id { get; set; }
        public AdditionalService Service { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
