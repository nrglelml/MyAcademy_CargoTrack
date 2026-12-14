using CargoTrack.DTO.DTOs.PriceDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Prices
{
    public class UpdateAdditionalServicePriceValidator : AbstractValidator<UpdateAdditionalServicePriceDto>
    {
        public UpdateAdditionalServicePriceValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("Ücret negatif olamaz.");
        }
    }
}
