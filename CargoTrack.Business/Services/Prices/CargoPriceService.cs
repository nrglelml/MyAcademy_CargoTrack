using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.DataAccess.Repositories.AdditionalServicePrices;
using CargoTrack.DataAccess.Repositories.CargoPrices;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.PriceDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using CargoTrack.Entity.Extensions;
using Mapster;

namespace CargoTrack.Business.Services.Prices
{
    public class CargoPriceService(ICargoPriceRepo _cargoPriceRepo,
                                  IAdditionalServicePriceRepo _additionalServicePriceRepo,
                                  IAuditLogService _auditLogService,
                                  IUnitOfWork _unitOfWork) : ICargoPriceService
    {
        public async Task<List<ResultCargoPriceDto>> GetRulesAsync()
        {
            var rules = await _cargoPriceRepo.GetAllAsync();
            return rules
                .OrderBy(r => r.DistanceType).ThenBy(r => r.DeliveryType)
                .Adapt<List<ResultCargoPriceDto>>();
        }

        public async Task<UpdateCargoPriceDto> GetRuleByIdAsync(Guid id)
        {
            var rule = await _cargoPriceRepo.GetByIdAsync(id)
                       ?? throw new NotFoundException("Fiyat kuralı", id);
            return rule.Adapt<UpdateCargoPriceDto>();
        }

        public async Task UpdateRuleAsync(UpdateCargoPriceDto dto)
        {
            var rule = await _cargoPriceRepo.GetByIdAsync(dto.Id)
                       ?? throw new NotFoundException("Fiyat kuralı", dto.Id);

            var oldValues = new { rule.BasePrice, rule.IncludedWeight, rule.PricePerExtraKg, rule.EstimatedDeliveryDays, rule.IsActive };

            dto.Adapt(rule);

            // Fiyat değişiklikleri kritik işlemdir: eski/yeni değerlerle loglanır
            await _auditLogService.LogAsync(AuditActionType.Update, nameof(CargoPrice), rule.Id,
                $"Fiyat kuralı güncellendi: {rule.DistanceType.GetDisplayName()} / {rule.DeliveryType.GetDisplayName()}",
                oldValues: oldValues,
                newValues: new { dto.BasePrice, dto.IncludedWeight, dto.PricePerExtraKg, dto.EstimatedDeliveryDays, dto.IsActive });

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<ResultAdditionalServicePriceDto>> GetAdditionalServicePricesAsync()
        {
            var prices = await _additionalServicePriceRepo.GetAllAsync();
            return prices.OrderBy(p => p.Service).Adapt<List<ResultAdditionalServicePriceDto>>();
        }

        public async Task<UpdateAdditionalServicePriceDto> GetAdditionalServicePriceByIdAsync(Guid id)
        {
            var price = await _additionalServicePriceRepo.GetByIdAsync(id)
                        ?? throw new NotFoundException("Ek hizmet ücreti", id);
            return price.Adapt<UpdateAdditionalServicePriceDto>();
        }

        public async Task UpdateAdditionalServicePriceAsync(UpdateAdditionalServicePriceDto dto)
        {
            var price = await _additionalServicePriceRepo.GetByIdAsync(dto.Id)
                        ?? throw new NotFoundException("Ek hizmet ücreti", dto.Id);

            var oldValues = new { price.Price, price.IsActive };

            dto.Adapt(price);

            await _auditLogService.LogAsync(AuditActionType.Update, nameof(AdditionalServicePrice), price.Id,
                $"Ek hizmet ücreti güncellendi: {price.Service.GetDisplayName()}",
                oldValues: oldValues,
                newValues: new { dto.Price, dto.IsActive });

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
