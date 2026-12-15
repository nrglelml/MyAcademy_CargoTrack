using CargoTrack.DTO.DTOs.DashboardDtos;
using CargoTrack.Entity.Entities.Enums;
using CargoTrack.Entity.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.ViewComponents
{
    public class StatusChartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IEnumerable<StatusCountDto> items, string title = "Durum Dağılımı", string? subtitle = null)
        {
            var visible = items.Where(i => i.Count > 0).ToList();

            ViewBag.Title = title;
            ViewBag.Subtitle = subtitle;
            ViewBag.Total = visible.Sum(i => i.Count);

            // Grafik ayarları canvas'a JSON olarak yazılır; panel.js Chart.js ile çizer
            ViewBag.ChartConfig = new
            {
                type = "doughnut",
                labels = visible.Select(i => i.Status.GetDisplayName()),
                data = visible.Select(i => i.Count),
                colors = visible.Select(i => ColorOf(i.Status))
            };

            return View(visible);
        }

        // Durum renkleri panellerdeki rozetlerle uyumlu
        private static string ColorOf(CargoStatus status) => status switch
        {
            CargoStatus.Created => "#c4c6ce",
            CargoStatus.AtOriginBranch => "#afc8ee",
            CargoStatus.InTransferCenter => "#486081",
            CargoStatus.AtDestinationBranch => "#6f87aa",
            CargoStatus.OutForDelivery => "#fd8b00",
            CargoStatus.Delivered => "#2e7d32",
            CargoStatus.DeliveryFailed => "#c62828",
            CargoStatus.ReturnInProgress => "#8e24aa",
            CargoStatus.ReturnedToSender => "#4a148c",
            _ => "#74777e"
        };
    }
}