using CargoTrack.Business.Rules;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities.Enums;
using FluentValidation;

namespace CargoTrack.Business.Validators.Cargos
{
    public class ChangeCargoStatusValidator : AbstractValidator<ChangeCargoStatusDto>
    {
        public ChangeCargoStatusValidator()
        {
            RuleFor(x => x.CargoId).NotEmpty();

            RuleFor(x => x.NewStatus).IsInEnum().WithMessage("Geçerli bir durum seçin.")
                .Must(status => !CargoStatusTransitions.StatusesWithDedicatedFlow.Contains(status))
                .WithMessage("Teslimat ve başarısız teslimat işlemleri kendi ekranlarından yapılmalıdır.");

            RuleFor(x => x.TransferCenterId).NotEmpty()
                .When(x => x.NewStatus == CargoStatus.InTransferCenter)
                .WithMessage("Transfer merkezi seçilmelidir.");

            RuleFor(x => x.Description).MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        }
    }
}