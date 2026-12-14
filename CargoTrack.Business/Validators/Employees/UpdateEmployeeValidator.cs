using CargoTrack.DTO.DTOs.EmployeeDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Employees
{
    public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeDto>
    {
        public UpdateEmployeeValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Position).IsInEnum().WithMessage("Geçerli bir pozisyon seçin.");
            RuleFor(x => x.HireDate).LessThanOrEqualTo(DateTime.Today).WithMessage("İşe giriş tarihi ileri bir tarih olamaz.");

            When(x => EmployeeWorkplaceRules.WorksAtTransferCenter(x.Position), () =>
            {
                RuleFor(x => x.TransferCenterId).NotEmpty().WithMessage("Transfer merkezi seçilmelidir.");
                RuleFor(x => x.BranchId).Empty().WithMessage("Transfer merkezi personeli bir şubeye bağlanamaz.");
            }).Otherwise(() =>
            {
                RuleFor(x => x.BranchId).NotEmpty().WithMessage("Şube seçilmelidir.");
                RuleFor(x => x.TransferCenterId).Empty().WithMessage("Şube personeli bir transfer merkezine bağlanamaz.");
            });
        }
    }
}
