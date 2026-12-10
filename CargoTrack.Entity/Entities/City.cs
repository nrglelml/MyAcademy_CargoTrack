using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    public class City:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        // Fiyat/SLA hesabında şehir içi / bölge içi / bölgeler arası ayrımı için
        public Region Region { get; set; }

        //Navigation Properties
        public IList<Branch> Branches { get; set; } = new List<Branch>();
        public IList<TransferCenter> TransferCenters { get; set; } = new List<TransferCenter>();
    }
}
