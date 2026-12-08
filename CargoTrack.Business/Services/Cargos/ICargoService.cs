using CargoTrack.DTO.DTOs.CargoDtos;

namespace CargoTrack.Business.Services.Cargos
{
   public interface ICargoService
    {
        //kargo bulunamazsa null döner
        Task<CargoTrackingDto?> GetTrackingInfoAsync(string trackCode);
    }
}
