using CargoTrack.Business.Services.Dashboards;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class DashboardController(IDashboardService _dashboardService) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            return View(await _dashboardService.GetAdminDashboardAsync());
        }
    }
}
