using CargoTrack.DTO.DTOs.PriceDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Prices
{
    public class UpdateCargoPriceValidator : AbstractValidator<UpdateCargoPriceDto>
    {
        public UpdateCargoPriceValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.BasePrice).GreaterThan(0).WithMessage("Baz ücret 0'dan büyük olmalıdır.");
            RuleFor(x => x.IncludedWeight).GreaterThanOrEqualTo(0).WithMessage("Dahil ağırlık negatif olamaz.");
            RuleFor(x => x.PricePerExtraKg).GreaterThanOrEqualTo(0).WithMessage("Ek kg ücreti negatif olamaz.");
            RuleFor(x => x.EstimatedDeliveryDays).InclusiveBetween(1, 15).WithMessage("Teslim süresi 1 - 15 gün arasında olmalıdır.");
        }
    }
}
