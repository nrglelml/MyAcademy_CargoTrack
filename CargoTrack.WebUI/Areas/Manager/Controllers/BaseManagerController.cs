using CargoTrack.WebUI.Consts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Manager.Controllers
{
    // Admin de şube paneline girebilir. Admin bir şubeye bağlı olmadığı için tüm şubelerin
    // kargolarını görür ve kargo kabulünde gönderici şubesini kendisi seçer. Teslimat işlemleri ise personel
    // kaydı gerektirdiğinden Admin tarafından yapılamaz (servis BusinessRuleException fırlatır).
    [Area(Area.Manager)]
    [Authorize(Roles = $"{Roles.Manager},{Roles.Admin}")]
    public abstract class BaseManagerController : Controller
    {
       
    }
}
