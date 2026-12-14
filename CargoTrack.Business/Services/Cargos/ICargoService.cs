using CargoTrack.DataAccess.Common;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.DTO.DTOs.Cargos;

namespace CargoTrack.Business.Services.Cargos
{
   public interface ICargoService
    {
        //kargo bulunamazsa null döner
        Task<CargoTrackingDto?> GetTrackingInfoAsync(string trackCode);

        Task<CargoCreatedDto> CreateAsync(CreateCargoDto createCargoDto);

        // Rol bazlı filtreli liste: Manager yalnızca kendi şubesinin, User yalnızca kendi kargolarını görür
        Task<PagedResult<ResultCargoDto>> GetListAsync(CargoListFilterDto filter);

        // Giriş yapmış kullanıcı için detay; yetkisi yoksa ForbiddenException
        Task<CargoDetailDto> GetDetailAsync(Guid id);

        // Şubenin günlük işleri. Manager için kendi şubesi; Admin branchId ile seçer.
        Task<DailyOperationsDto> GetDailyOperationsAsync(Guid? branchId);
    }
}
