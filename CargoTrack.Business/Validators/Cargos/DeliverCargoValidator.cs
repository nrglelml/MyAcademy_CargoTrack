using CargoTrack.Business.Rules;
using CargoTrack.DTO.DTOs.CargoDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Cargos
{
    public class DeliverCargoValidator : AbstractValidator<DeliverCargoDto>
    {
        public DeliverCargoValidator()
        {
            RuleFor(x => x.CargoId).NotEmpty();

            RuleFor(x => x.DeliveryCode).NotEmpty().WithMessage("Teslimat kodu boş bırakılamaz.")
                .Length(DeliveryCodeGenerator.Length).WithMessage("Teslimat kodu 6 haneli olmalıdır.")
                .Matches(@"^\d+$").WithMessage("Teslimat kodu yalnızca rakamlardan oluşur.");

            RuleFor(x => x.ReceivedByName).NotEmpty().WithMessage("Teslim alan kişinin adı boş bırakılamaz.")
                .MaximumLength(100);
        }
    }
}