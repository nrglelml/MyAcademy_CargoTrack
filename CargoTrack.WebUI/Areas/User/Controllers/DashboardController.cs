using CargoTrack.Business.Services.Cargos;
using CargoTrack.DTO.DTOs.CargoDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.User.Controllers
{
    public class DashboardController(ICargoService _cargoService) : BaseUserController
    {
        
        public async Task<IActionResult> Index([FromQuery] CargoListFilterDto filter)
        {
            ViewBag.Filter = filter;
            var page = await _cargoService.GetListAsync(filter);
            return View(page);
        }
    }
}
