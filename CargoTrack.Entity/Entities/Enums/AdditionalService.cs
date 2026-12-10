using System.ComponentModel.DataAnnotations;

namespace CargoTrack.Entity.Entities.Enums
{
    [Flags] //sayesinde bir kargoda birden fazla hizmet tek kolonda tutulur
    public enum AdditionalService
    {
        [Display(Name = "Yok")] None = 0,
        [Display(Name = "Sigorta")] Insurance = 1,
        [Display(Name = "Kırılabilir Ambalaj")] Fragile = 2,
        [Display(Name = "SMS Bilgilendirme")] SmsNotification = 4
    }
}
