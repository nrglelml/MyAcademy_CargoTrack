using CargoTrack.Entity.Entities.Common;

namespace CargoTrack.Entity.Entities
{
    public class Branch:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid CityId { get; set; }

        //Navigation Properties
        public City City { get; set; } = null!;
        public IList<Employee> Employees { get; set; } = new List<Employee>();
        public IList<Cargo> OriginCargos { get; set; } = new List<Cargo>();
        public IList<Cargo> DestinationCargos { get; set; } = new List<Cargo>();
    }
}
