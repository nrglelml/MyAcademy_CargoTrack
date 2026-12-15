using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using System.Linq.Expressions;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    public interface ICargoRepo : IRepository<Cargo>
    {
        //Herkese açık takip ekranı; şubeler, gönderici/alıcı ve hareketlerle
        Task<Cargo?> GetByTrackCodeWithDetailsAsync(string trackCode);
        //Detay ekranı; tüm ilişkilerle (hareketler, teslimat, başarısız denemeler)
        Task<Cargo?> GetDetailByIdAsync(Guid id);

        Task<bool> TrackCodeExistsAsync(string trackCode);

        // Filtreli ve sayfalı liste (gönderici, alıcı ve şubelerle birlikte)
        Task<PagedResult<Cargo>> GetPagedListAsync(CargoListQuery query);

        // Günlük işler için, koşula uyan kargo sayısı + en acil ilk  kayıt
        Task<PagedResult<Cargo>> GetQueueAsync(Expression<Func<Cargo, bool>> predicate, int take);


        // Dashboard sayaçları (branchId verilirse o şubeye gelen/giden kargolar)
        Task<CargoStatistics> GetStatisticsAsync(Guid? branchId, DateTime today);

        // Durum dağılımı (pasta grafiği)
        Task<List<StatusCount>> CountByStatusAsync(Guid? branchId);

        // Gün gün kabul edilen kargo sayısı (branchId verilirse o şubeden çıkanlar); kargo olmayan günler dönmez
        Task<List<DailyCount>> CountShipmentsPerDayAsync(Guid? branchId, DateTime from);

        // En yoğun şubeler: from tarihinden beri çıkan + gelen kargo sayısına göre
        Task<List<BranchCount>> GetBusiestBranchesAsync(DateTime from, int take);

        // Müşterinin aktif gönderdiği / aktif kendisine gelen / tamamlanan kargo sayıları
        Task<CustomerCargoStatistics> GetCustomerStatisticsAsync(Guid customerId);

        // Müşteriye gelen ve tahmini teslimi en yakın aktif kargo
        Task<Cargo?> GetNextIncomingAsync(Guid customerId);
    }
}
