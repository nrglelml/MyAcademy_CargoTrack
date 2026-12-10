using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities.Enums
{
    public enum AuditActionType
    {
        [Display(Name = "Ekleme")] Create = 1,
        [Display(Name = "Güncelleme")] Update = 2,
        [Display(Name = "Silme")] Delete = 3,
        [Display(Name = "Durum Değişikliği")] StatusChange = 4
    }
}
