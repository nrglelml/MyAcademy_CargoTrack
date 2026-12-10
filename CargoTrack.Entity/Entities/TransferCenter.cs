using CargoTrack.Entity.Entities.Common;

namespace CargoTrack.Entity.Entities
{
     
      /// Kargo şubeler arasında bir veya birden fazla transfer merkezi üzerinden ilerleyebilir.
      /// Hangi merkezlerden geçtiği CargoMovement kayıtlarından izlenir.
      
    public class TransferCenter : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid CityId { get; set; }

        //Navigation Properties
        public City City { get; set; } = null!;
        public IList<Employee> Employees { get; set; } = new List<Employee>();
        public IList<CargoMovement> Movements { get; set; } = new List<CargoMovement>();
    }
}
