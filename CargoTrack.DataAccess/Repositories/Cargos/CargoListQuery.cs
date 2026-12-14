using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    // Kargo listesi sorgu parametreleri. Servis, kullanıcının rolüne göre BranchId / CustomerId'yi
    // zorunlu olarak doldurur (Manager → kendi şubesi, User → kendisi).
    public class CargoListQuery
    {
        public Guid? BranchId { get; set; }
        public CargoDirection Direction { get; set; } = CargoDirection.All;
        public Guid? CustomerId { get; set; }

        public List<CargoStatus> Statuses { get; set; } = [];
        public string? Search { get; set; }
        public bool OnlyDelayed { get; set; }
        public bool OnlyProblems { get; set; }
        public bool? Completed { get; set; }

        // Gecikme hesabı için "bugün"; servis verir
        public DateTime Today { get; set; } = DateTime.Today;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}