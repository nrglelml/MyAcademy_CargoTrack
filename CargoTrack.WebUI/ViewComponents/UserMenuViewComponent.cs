using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Entities;
using CargoTrack.WebUI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.ViewComponents
{

    public class UserMenuViewComponent(UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string variant = "public")
        {
            var model = new UserMenuViewModel();

            var viewName = variant == "panel" ? "Panel" : "Default";

            if (User.Identity?.IsAuthenticated != true)
                return View(model);

            var user = await _userManager.GetUserAsync(HttpContext.User);
            model.IsAuthenticated = true;
            model.FullName = user is null ? User.Identity.Name ?? "" : $"{user.FirstName} {user.LastName}".Trim();
            model.Initials = string.Concat(model.FullName
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .Select(part => char.ToUpper(part[0], new System.Globalization.CultureInfo("tr-TR"))));

            if (HttpContext.User.IsInRole(RoleNames.Admin))
            {
                model.RoleLabel = "Yönetici";
                model.Links.Add(new("Yönetim Paneli", "/Admin/Dashboard/Index", "admin_panel_settings"));
                model.Links.Add(new("Tüm Kargolar", "/Manager/Cargo/Index", "inventory_2"));
            }
            else if (HttpContext.User.IsInRole(RoleNames.Manager))
            {
                model.RoleLabel = "Şube Müdürü";
                model.Links.Add(new("Şube Paneli", "/Manager/Dashboard/Index", "store"));
                model.Links.Add(new("Günlük Operasyon", "/Manager/Cargo/Operations", "assignment"));
                model.Links.Add(new("Yeni Kargo Kabul", "/Manager/Cargo/Create", "add_box"));
            }
            else if (HttpContext.User.IsInRole(RoleNames.User))
            {
                model.RoleLabel = "Müşteri";
                model.Links.Add(new("Kargolarım", "/User/Dashboard/Index", "package_2"));
            }

            return View(viewName,model);
        }
    }
}