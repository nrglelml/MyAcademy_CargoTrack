using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    // Kargo listesi filtreleri (query string'den bağlanır: ?Direction=Incoming&Status=OutForDelivery&PageNumber=2)
    public class CargoListFilterDto
    {
        public CargoDirection Direction { get; set; } = CargoDirection.All;
        public CargoStatus? Status { get; set; }
        public string? Search { get; set; }
        public bool OnlyDelayed { get; set; }

        // Sorunlu kargolar: geciken, teslim edilemeyen veya iade sürecindeki kargolar
        public bool OnlyProblems { get; set; }

        // null: tümü, false: süreci devam edenler, true: tamamlananlar (teslim edildi / iade edildi)
        public bool? Completed { get; set; }

        // Yalnızca Admin için: belirli bir şubenin kargoları. Manager için servis kendi şubesini kullanır.
        public Guid? BranchId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

      
    }
}