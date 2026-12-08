using CargoTrack.WebUI.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
   [Authorize(Roles = Roles.Admin)]
    public abstract class BaseAdminController : Controller
    {
     
    }
}
