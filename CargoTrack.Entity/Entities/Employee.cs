using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    public class Employee : BaseEntity
    {
        public Guid AppUserId { get; set; }
        public EmployeePosition Position { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid? BranchId { get; set; }
        public Guid? TransferCenterId { get; set; }

        //Navigation Properties
        public AppUser AppUser { get; set; } = null!;
        public Branch? Branch { get; set; }
        public TransferCenter? TransferCenter { get; set; }
        public IList<Delivery> Deliveries { get; set; } = new List<Delivery>();
        public IList<DeliveryException> DeliveryExceptions { get; set; } = new List<DeliveryException>();
    }
}
