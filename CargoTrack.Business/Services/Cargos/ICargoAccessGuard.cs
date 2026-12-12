using CargoTrack.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Cargos
{
    // Kargo üzerinde işlem yapma yetkisi: Admin her kargoda, Manager yalnızca
    // gönderici veya varış şubesi kendi şubesi olan kargolarda işlem yapabilir.
    public interface ICargoAccessGuard
    {
        Task EnsureCanOperateAsync(Cargo cargo);

        // Kargo kabulünde gönderici şubesi: Manager için her zaman kendi şubesi,
        // Admin için formda seçilen şube.
        Task<Guid> ResolveOriginBranchIdAsync(Guid requestedBranchId);

        // İşlemi yapan kullanıcı (hareket kaydına yazılır)
        Guid GetPerformingUserId();
    }
}
