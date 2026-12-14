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
    }
}
