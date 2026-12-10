using System.ComponentModel.DataAnnotations;

namespace CargoTrack.Entity.Entities.Enums
{
    public enum EmployeePosition
    {
        [Display(Name = "Şube Müdürü")] Manager = 1,
        [Display(Name = "Gişe Personeli")] Clerk = 2,
        [Display(Name = "Kurye")] Courier = 3,
        [Display(Name = "Transfer Merkezi Personeli")] TransferStaff = 4
    }
}
