
using CargoTrack.DTO.DTOs.CargoDtos;

namespace CargoTrack.Business.Services.Pricing
{
    public interface ICargoPricingService
    {
        Task<CargoPriceQuoteDto> CalculateAsync(CalculatePriceDto request, DateTime? shipmentDate = null);
    }
}
