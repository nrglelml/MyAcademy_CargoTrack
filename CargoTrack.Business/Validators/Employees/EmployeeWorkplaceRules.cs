using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Validators.Employees
{
    // Pozisyona göre çalışma yeri: transfer personeli merkeze, diğerleri şubeye bağlıdır
    public static class EmployeeWorkplaceRules
    {
        public static bool WorksAtTransferCenter(EmployeePosition position)
            => position == EmployeePosition.TransferStaff;
    }
}
