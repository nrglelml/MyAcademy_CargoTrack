using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    public class CargoMovement : BaseEntity
    {
        public Guid CargoId { get; set; }

        public CargoStatus? FromStatus { get; set; } 
        public CargoStatus ToStatus { get; set; }
        public DateTime MovementDate { get; set; }
        public string? Description { get; set; }

        // Hareketin gerçekleştiği yer: şube veya transfer merkezi
        public Guid? BranchId { get; set; }
        public Guid? TransferCenterId { get; set; }

        // İşlemi yapan kullanıcı (personel veya admin)
        public Guid PerformedByUserId { get; set; }

        //Navigation Properties
        public Cargo Cargo { get; set; } = null!;
        public Branch? Branch { get; set; }
        public TransferCenter? TransferCenter { get; set; }
        public AppUser PerformedByUser { get; set; } = null!;
    }
}
