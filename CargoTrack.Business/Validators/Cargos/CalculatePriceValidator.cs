using CargoTrack.DTO.DTOs.CargoDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Cargos
{
    public class CalculatePriceValidator : AbstractValidator<CalculatePriceDto>
    {
        public CalculatePriceValidator()
        {
            RuleFor(x => x.OriginBranchId).NotEmpty().WithMessage("Gönderici şubesi seçilmelidir.");
            RuleFor(x => x.DestinationBranchId).NotEmpty().WithMessage("Varış şubesi seçilmelidir.")
                .NotEqual(x => x.OriginBranchId).WithMessage("Gönderici ve varış şubesi aynı olamaz.");

            RuleFor(x => x.Weight).GreaterThan(0).WithMessage("Ağırlık 0'dan büyük olmalıdır.")
                                  .LessThanOrEqualTo(1000).WithMessage("Ağırlık en fazla 1000 kg olabilir.");

            RuleFor(x => x.Width).InclusiveBetween(1, 300).WithMessage("En 1 - 300 cm arasında olmalıdır.");
            RuleFor(x => x.Length).InclusiveBetween(1, 300).WithMessage("Boy 1 - 300 cm arasında olmalıdır.");
            RuleFor(x => x.Height).InclusiveBetween(1, 300).WithMessage("Yükseklik 1 - 300 cm arasında olmalıdır.");

            RuleFor(x => x.DeliveryType).IsInEnum().WithMessage("Geçerli bir teslimat tipi seçin.");
            RuleForEach(x => x.AdditionalServices).IsInEnum().WithMessage("Geçersiz ek hizmet.");
        }
    }
}