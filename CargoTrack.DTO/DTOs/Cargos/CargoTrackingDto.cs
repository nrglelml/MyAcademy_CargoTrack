using CargoTrack.Entity.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DTO.DTOs.Cargos
{
    /// <summary>Giriş gerektirmeyen takip ekranı için; kişisel veriler maskelenir.</summary>
    public class CargoTrackingDto
    {
        public string TrackCode { get; set; } = string.Empty;
        public CargoStatus CargoStatus { get; set; }
        public CargoType CargoType { get; set; }
        public DateTime ShipmentDate { get; set; }
        public DateTime EstimatedArrivalDate { get; set; }
        public double Weight { get; set; }

        public string OriginBranchName { get; set; } = string.Empty;
        public string OriginBranchCityName { get; set; } = string.Empty;
        public string DestinationBranchName { get; set; } = string.Empty;
        public string DestinationBranchCityName { get; set; } = string.Empty;

        public string MaskedSenderName { get; set; } = string.Empty;
        public string MaskedReceiverName { get; set; } = string.Empty;
    }
}
