using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    //Başarısız teslimat denemesi: gerekçe, tarih ve deneme numarası
    public class DeliveryException : BaseEntity
    {
        public Guid CargoId { get; set; }
        public Guid EmployeeId { get; set; }
        public DeliveryExceptionReason Reason { get; set; }
        public int AttemptNumber { get; set; }
        public DateTime OccurredAt { get; set; }
        public string? Description { get; set; }

        //Navigation Properties
        public Cargo Cargo { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
    }
}
