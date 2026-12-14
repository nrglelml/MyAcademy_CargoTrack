using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities.Enums;
using FluentValidation;

namespace CargoTrack.Business.Validators.Cargos
{
    public class FailedDeliveryValidator : AbstractValidator<FailedDeliveryDto>
    {
        public FailedDeliveryValidator()
        {
            RuleFor(x => x.CargoId).NotEmpty();
            RuleFor(x => x.Reason).IsInEnum().WithMessage("Geçerli bir gerekçe seçin.");

            // "Diğer" seçildiyse açıklama zorunlu
            RuleFor(x => x.Description).NotEmpty()
                .When(x => x.Reason == DeliveryExceptionReason.Other)
                .WithMessage("'Diğer' gerekçesi için açıklama yazılmalıdır.");

            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}