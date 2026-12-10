using CargoTrack.Entity.Entities.Common;

namespace CargoTrack.Entity.Entities
{
    //Başarılı teslimat kaydı (kargo başına en fazla bir tane).
    public class Delivery : BaseEntity
    {
        public Guid CargoId { get; set; }
        public Guid EmployeeId { get; set; }                       // Teslim eden kurye
        public DateTime DeliveredAt { get; set; }
        public string ReceivedByName { get; set; } = string.Empty; // Teslim alan kişi
        public bool IsDeliveryCodeVerified { get; set; }

        //Navigation Properties
        public Cargo Cargo { get; set; } = null!;
        public Employee Employee { get; set; } = null!;
    }
}
