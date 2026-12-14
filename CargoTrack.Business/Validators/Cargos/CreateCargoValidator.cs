using CargoTrack.DTO.DTOs.CargoDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Cargos
{
    public class CreateCargoValidator : AbstractValidator<CreateCargoDto>
    {
        public CreateCargoValidator()
        {
            // Şube, ölçü, teslimat tipi kuralları tekrar yazılmasın diye
            Include(new CalculatePriceValidator());

            RuleFor(x => x.CargoType).IsInEnum().WithMessage("Geçerli bir gönderi tipi seçin.");

            // Gönderici
            RuleFor(x => x.SenderFirstName).NotEmpty().WithMessage("Gönderici adı boş bırakılamaz.").MaximumLength(50);
            RuleFor(x => x.SenderLastName).NotEmpty().WithMessage("Gönderici soyadı boş bırakılamaz.").MaximumLength(50);
            RuleFor(x => x.SenderPhoneNumber).NotEmpty().WithMessage("Gönderici telefonu boş bırakılamaz.")
                .Matches(ValidationRules.PhoneNumberPattern).WithMessage(ValidationRules.PhoneNumberMessage);
            RuleFor(x => x.SenderEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.SenderEmail))
                .WithMessage("Geçerli bir e-posta adresi girin.");

            // Alıcı
            RuleFor(x => x.ReceiverFirstName).NotEmpty().WithMessage("Alıcı adı boş bırakılamaz.").MaximumLength(50);
            RuleFor(x => x.ReceiverLastName).NotEmpty().WithMessage("Alıcı soyadı boş bırakılamaz.").MaximumLength(50);
            RuleFor(x => x.ReceiverPhoneNumber).NotEmpty().WithMessage("Alıcı telefonu boş bırakılamaz.")
                .Matches(ValidationRules.PhoneNumberPattern).WithMessage(ValidationRules.PhoneNumberMessage);
            RuleFor(x => x.ReceiverEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.ReceiverEmail))
                .WithMessage("Geçerli bir e-posta adresi girin.");
            RuleFor(x => x.ReceiverAddress).NotEmpty().WithMessage("Teslimat adresi boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Adres en fazla 500 karakter olabilir.");

            RuleFor(x => x.Note).MaximumLength(500).WithMessage("Not en fazla 500 karakter olabilir.");
        }
    }
}