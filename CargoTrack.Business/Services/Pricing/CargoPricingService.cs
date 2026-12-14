using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Rules;
using CargoTrack.DataAccess.Repositories.AdditionalServicePrices;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.Repositories.CargoPrices;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities.Enums;
using CargoTrack.Entity.Extensions;

namespace CargoTrack.Business.Services.Pricing
{
    public class CargoPricingService(ICargoPriceRepo _cargoPriceRepo, IBranchRepo _branchRepo, IAdditionalServicePriceRepo _additionalServicePriceRepo) : ICargoPricingService
    {
        // Ağırlık, desi, şehir/bölge, teslimat tipi ve ek hizmetlere göre ücret + tahmini teslim
        public async Task<CargoPriceQuoteDto> CalculateAsync(CalculatePriceDto request, DateTime? shipmentDate = null)
        {
            // şubelerin şehir/bölgesine göre mesafe tipi
            var origin = await _branchRepo.GetByIdWithCityAsync(request.OriginBranchId)
                         ?? throw new NotFoundException("Gönderici şubesi", request.OriginBranchId);
            var destination = await _branchRepo.GetByIdWithCityAsync(request.DestinationBranchId)
                              ?? throw new NotFoundException("Varış şubesi", request.DestinationBranchId);

            if (!origin.IsActive)
                throw new BusinessRuleException($"{origin.Name} şu an pasif; kargo kabul edemez.");
            if (!destination.IsActive)
                throw new BusinessRuleException($"{destination.Name} şu an pasif; bu şubeye kargo gönderilemez.");

            var distanceType = DistanceResolver.Resolve(origin.City, destination.City);

            // desi ve ücretlendirilecek ağırlık
            var desi = CargoMeasurement.CalculateDesi(request.Width, request.Length, request.Height);
            var chargeableWeight = CargoMeasurement.CalculateChargeableWeight(request.Weight, desi);

            // fiyat kuralı (mesafe × teslimat tipi)
            var rule = await _cargoPriceRepo.GetActiveRuleAsync(distanceType, request.DeliveryType)
                       ?? throw new BusinessRuleException(
                           $"{distanceType.GetDisplayName()} / {request.DeliveryType.GetDisplayName()} için tanımlı bir fiyat kuralı yok.");

            var extraWeight = Math.Max(0, chargeableWeight - rule.IncludedWeight);
            var extraWeightPrice = extraWeight * rule.PricePerExtraKg;

            // Ek hizmetler
            var additionalServicesPrice = await CalculateAdditionalServicesPriceAsync(request.AdditionalServices);

            // SLA
            var start = shipmentDate ?? DateTime.Now;
            var estimatedDeliveryDate = SlaCalculator.CalculateEstimatedDeliveryDate(start, rule.EstimatedDeliveryDays);

            return new CargoPriceQuoteDto
            {
                Desi = desi,
                ChargeableWeight = chargeableWeight,
                DistanceType = distanceType,
                BasePrice = rule.BasePrice,
                ExtraWeightPrice = Round(extraWeightPrice),
                AdditionalServicesPrice = Round(additionalServicesPrice),
                TotalPrice = Round(rule.BasePrice + extraWeightPrice + additionalServicesPrice),
                EstimatedDeliveryDays = rule.EstimatedDeliveryDays,
                EstimatedDeliveryDate = estimatedDeliveryDate
            };
        }

        private async Task<decimal> CalculateAdditionalServicesPriceAsync(List<AdditionalService> selected)
        {
            var services = selected.Where(s => s != AdditionalService.None).Distinct().ToList();
            if (services.Count == 0)
                return 0m;

            var prices = await _additionalServicePriceRepo.GetActiveAsync();
            decimal total = 0m;

            foreach (var service in services)
            {
                var price = prices.FirstOrDefault(p => p.Service == service)
                            ?? throw new BusinessRuleException($"'{service.GetDisplayName()}' hizmeti şu an sunulmuyor.");
                total += price.Price;
            }

            return total;
        }

        private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
