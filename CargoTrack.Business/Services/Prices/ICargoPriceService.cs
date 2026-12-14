using CargoTrack.DTO.DTOs.PriceDtos;

namespace CargoTrack.Business.Services.Prices
{
    public interface ICargoPriceService
    {
        Task<List<ResultCargoPriceDto>> GetRulesAsync();
        Task<UpdateCargoPriceDto> GetRuleByIdAsync(Guid id);
        Task UpdateRuleAsync(UpdateCargoPriceDto dto);

        Task<List<ResultAdditionalServicePriceDto>> GetAdditionalServicePricesAsync();
        Task<UpdateAdditionalServicePriceDto> GetAdditionalServicePriceByIdAsync(Guid id);
        Task UpdateAdditionalServicePriceAsync(UpdateAdditionalServicePriceDto dto);
    }
}
