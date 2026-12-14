using CargoTrack.DTO.DTOs.BranchDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Branches
{
    public class UpdateBranchValidator : AbstractValidator<UpdateBranchDto>
    {
        public UpdateBranchValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().WithMessage("Şube adı boş bırakılamaz.")
                                .MaximumLength(100).WithMessage("Şube adı en fazla 100 karakter olabilir.");
            RuleFor(x => x.CityId).NotEmpty().WithMessage("Şehir seçilmelidir.");
            RuleFor(x => x.Address).MaximumLength(500).WithMessage("Adres en fazla 500 karakter olabilir.");
            RuleFor(x => x.PhoneNumber).Matches(ValidationRules.PhoneNumberPattern)
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
                .WithMessage(ValidationRules.PhoneNumberMessage);
        }
    }
}