using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities.Enums
{
    public enum CargoType
    {
        [Display(Name = "Dosya / Evrak")] Document = 1,
        [Display(Name = "Koli / Paket")] Parcel = 2
    }
}
