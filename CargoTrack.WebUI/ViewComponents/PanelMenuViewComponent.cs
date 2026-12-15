using CargoTrack.Entity.Constants;
using CargoTrack.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.ViewComponents
{
    public class PanelMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var area = RouteValue("area");
            var model = area switch
            {
                "Admin" => AdminMenu(),
                "Manager" => ManagerMenu(),
                _ => UserMenu()
            };

            return View(model);
        }


        private PanelMenuViewModel AdminMenu() => new()
        {
            PanelTitle = "Yönetim Paneli",
            HomeUrl = "/Admin/Dashboard/Index",
            Sections =
            [
                new(null,
                [
                    Item("Panel", "dashboard", "/Admin/Dashboard/Index", Is("Admin", "Dashboard")),
                    Item("Raporlar", "bar_chart", "/Admin/Report/Index", Is("Admin", "Report"))
                ]),
                new("Operasyon",
                [
                    Item("Tüm Kargolar", "inventory_2", "/Manager/Cargo/Index", Is("Manager", "Cargo", "Index")),
                    Item("Şube Paneli", "store", "/Manager/Dashboard/Index", Is("Manager", "Dashboard"))
                ]),
                new("Tanımlar",
                [
                    Item("Şubeler", "storefront", "/Admin/Branch/Index", Is("Admin", "Branch")),
                    Item("Transfer Merkezleri", "hub", "/Admin/TransferCenter/Index", Is("Admin", "TransferCenter")),
                    Item("Personel", "badge", "/Admin/Employee/Index", Is("Admin", "Employee")),
                    Item("Fiyatlar", "sell", "/Admin/Price/Index", Is("Admin", "Price"))
                ]),
                new("Sistem",
                [
                    Item("Kullanıcılar", "group", "/Admin/RoleAssign/Index", Is("Admin", "RoleAssign")),
                    Item("İşlem Kayıtları", "history", "/Admin/AuditLog/Index", Is("Admin", "AuditLog")),
                    Item("Hakkımızda", "info", "/Admin/About/Index", Is("Admin", "About"))
                ])
            ]
        };

        private PanelMenuViewModel ManagerMenu()
        {
            var status = Query("Status");
            var onlyProblems = string.Equals(Query("OnlyProblems"), "true", StringComparison.OrdinalIgnoreCase);
            var isCargoList = Is("Manager", "Cargo", "Index");

            var model = new PanelMenuViewModel
            {
                PanelTitle = "Şube Paneli",
                HomeUrl = "/Manager/Dashboard/Index",
                Sections =
                [
                    new(null,
                    [
                        Item("Panel", "dashboard", "/Manager/Dashboard/Index", Is("Manager", "Dashboard")),
                        Item("Günlük Operasyon", "assignment", "/Manager/Cargo/Operations", Is("Manager", "Cargo", "Operations"))
                    ]),
                    new("Kargolar",
                    [
                        Item("Şube Kargoları", "inventory_2", "/Manager/Cargo/Index",
                             isCargoList && status != "OutForDelivery" && !onlyProblems),
                        Item("Dağıtımdakiler", "local_shipping", "/Manager/Cargo/Index?Direction=Incoming&Status=OutForDelivery",
                             isCargoList && status == "OutForDelivery"),
                        Item("Sorunlu Kargolar", "report", "/Manager/Cargo/Index?OnlyProblems=true",
                             isCargoList && onlyProblems),
                        Item("Yeni Kargo Kabul", "add_box", "/Manager/Cargo/Create", Is("Manager", "Cargo", "Create"))
                    ])
                ]
            };

            // Admin şube ekranlarını da kullanır: yönetim paneline dönüş linki
            if (HttpContext.User.IsInRole(RoleNames.Admin))
                model.Sections.Insert(0, new(null, [Item("Yönetim Paneline Dön", "arrow_back", "/Admin/Dashboard/Index", false)]));

            return model;
        }

        private PanelMenuViewModel UserMenu()
        {
            var direction = Query("Direction");
            var completed = Query("Completed");
            var isList = Is("User", "Dashboard", "Index");

            return new PanelMenuViewModel
            {
                PanelTitle = "Kargolarım",
                HomeUrl = "/User/Dashboard/Index",
                Sections =
                [
                    new("Kargolarım",
                    [
                        Item("Tüm Kargolarım", "inventory_2", "/User/Dashboard/Index",
                             isList && string.IsNullOrEmpty(direction) && string.IsNullOrEmpty(completed)),
                        Item("Gönderdiklerim", "outbox", "/User/Dashboard/Index?Direction=Outgoing", isList && direction == "Outgoing"),
                        Item("Bana Gelenler", "move_to_inbox", "/User/Dashboard/Index?Direction=Incoming", isList && direction == "Incoming"),
                        Item("Geçmiş Teslimatlar", "task_alt", "/User/Dashboard/Index?Completed=true",
                             isList && string.IsNullOrEmpty(direction) && completed == "true")
                    ]),
                    new("CargoTrack",
                    [
                        Item("Kargo Sorgula", "search", "/Default/Index", false),
                        Item("Şubelerimiz", "storefront", "/Default/Branches", false)
                    ])
                ]
            };
        }


        private static PanelMenuItem Item(string text, string icon, string url, bool isActive) => new(text, icon, url, isActive);

        // Şu anki sayfa verilen area / controller (/ action) mı?
        private bool Is(string area, string controller, string? action = null)
            => RouteValue("area") == area
               && RouteValue("controller") == controller
               && (action is null || RouteValue("action") == action);

        private string? RouteValue(string key) => ViewContext.RouteData.Values[key]?.ToString();

        private string Query(string key) => HttpContext.Request.Query[key].ToString();
    }
}
