using CargoTrack.DTO.DTOs.Cargos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Cargos
{
   public interface ICargoService
    {
        //kargo bulunamazsa null döner
        Task<CargoTrackingDto?> GetTrackingInfoAsync(string trackCode);
    }
}
