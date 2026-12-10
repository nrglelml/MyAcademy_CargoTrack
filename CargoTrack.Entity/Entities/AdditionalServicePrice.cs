using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    //Ek hizmet ücretleri (Sigorta, Kırılabilir Ambalaj, SMS ...)
    public class AdditionalServicePrice : BaseEntity
    {
        public AdditionalService Service { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
