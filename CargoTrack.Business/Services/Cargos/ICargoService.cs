using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.DTO.DTOs.Cargos;

namespace CargoTrack.Business.Services.Cargos
{
   public interface ICargoService
    {
        //kargo bulunamazsa null döner
        Task<CargoTrackingDto?> GetTrackingInfoAsync(string trackCode);

       
        Task<CargoCreatedDto> CreateAsync(CreateCargoDto createCargoDto);
    }
}
