using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Manager.Controllers
{
    
    public class DashboardController : BaseManagerController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
