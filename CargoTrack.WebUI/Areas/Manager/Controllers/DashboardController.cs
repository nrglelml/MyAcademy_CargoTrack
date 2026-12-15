using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.Business.Services.Dashboards;
using CargoTrack.Entity.Constants;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Manager.Controllers
{

    public class DashboardController(IDashboardService _dashboardService,
                                       IBranchService _branchService,
                                       ICurrentUserService _currentUser) : BaseManagerController
    {
        public async Task<IActionResult> Index(Guid? branchId)
        {
            if (_currentUser.IsInRole(RoleNames.Admin))
            {
                var branches = await _branchService.GetAllAsync();
                ViewBag.Branches = branches
                    .Select(b => new SelectListItem($"{b.Name} ({b.City?.Name})", b.Id.ToString(), b.Id == branchId))
                    .ToList();
            }

            return View(await _dashboardService.GetManagerDashboardAsync(branchId));
        }
    }
}
