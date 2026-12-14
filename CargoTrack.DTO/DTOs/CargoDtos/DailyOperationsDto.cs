using CargoTrack.DTO.DTOs.Cargos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    public class DailyOperationsDto // şubenin günlük işleri
    {
        // Admin şube seçmeden açarsa kuyruklar boş gelir ve şube seçmesi istenir
        public bool RequiresBranchSelection { get; set; }
        public Guid? BranchId { get; set; }

        public CargoQueueDto AwaitingDispatch { get; set; } = new();  // Şubeden çıkış bekleyen
        public CargoQueueDto AwaitingDelivery { get; set; } = new();  // Dağıtıma çıkacak
        public CargoQueueDto OutForDelivery { get; set; } = new();    // Dağıtımda
        public CargoQueueDto AwaitingReturn { get; set; } = new();    // İade edilecek
        public CargoQueueDto DeliveredToday { get; set; } = new();    // Bugün teslim edilen
    }

    public class CargoQueueDto
    {
        public int TotalCount { get; set; }
        public List<ResultCargoDto> Items { get; set; } = [];
    }
}
