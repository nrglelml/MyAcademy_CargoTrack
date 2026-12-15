using CargoTrack.Business.Services.Cargos;
using CargoTrack.Business.Services.Dashboards;
using CargoTrack.DTO.DTOs.CargoDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.User.Controllers
{
    public class DashboardController(ICargoService _cargoService,IDashboardService _dashboardService) : BaseUserController
    {
        
        public async Task<IActionResult> Index([FromQuery] CargoListFilterDto filter)
        {
            ViewBag.Filter = filter;
            ViewBag.Summary = await _dashboardService.GetUserSummaryAsync();
            var page = await _cargoService.GetListAsync(filter);
            return View(page);
        }

        public async Task<IActionResult> Detail(Guid id)
        {
            return View(await _cargoService.GetDetailAsync(id));
        }
    }
}
