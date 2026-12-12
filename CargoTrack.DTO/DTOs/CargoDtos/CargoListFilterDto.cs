using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.Cargos
{
    // Kargo listesi filtreleri (query string'den bağlanır: ?Direction=Incoming&Status=OutForDelivery&PageNumber=2)
    public class CargoListFilterDto
    {
        public CargoDirection Direction { get; set; } = CargoDirection.All;
        public CargoStatus? Status { get; set; }
        public string? Search { get; set; }
        public bool OnlyDelayed { get; set; }

        // Yalnızca Admin için: belirli bir şubenin kargoları. Manager için servis kendi şubesini kullanır.
        public Guid? BranchId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}