using CargoTrack.Entity.Entities.Common;

namespace CargoTrack.Entity.Entities
{
    public class Address:BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string FullAddress { get; set; } = string.Empty;
        public Guid CityId { get; set; }
        public Guid CustomerId { get; set; }

        //Navigation Properties
        public City City { get; set; } = null!;
        public Customer Customer { get; set; } = null!;

    }
}
