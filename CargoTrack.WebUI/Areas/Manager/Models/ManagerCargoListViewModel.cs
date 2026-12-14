using CargoTrack.DataAccess.Common;
using CargoTrack.DTO.DTOs.CargoDtos;

namespace CargoTrack.WebUI.Areas.Manager.Models
{
    public class ManagerCargoListViewModel
    {
        public CargoListFilterDto Filter { get; set; } = new();
        public PagedResult<ResultCargoDto> Page { get; set; } = new();
    }
}
