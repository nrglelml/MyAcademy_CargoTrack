using CargoTrack.DTO.DTOs.DashboardDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.ViewComponents
{
    // Gün gün kabul edilen kargo (sütun grafik)
    public class DailyCargoChartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IEnumerable<DailyCountDto> days, string title = "Son 7 Gün · Kabul Edilen Kargo")
        {
            var list = days.ToList();

            ViewBag.Title = title;
            ViewBag.Total = list.Sum(d => d.Count);
            ViewBag.ChartConfig = new
            {
                type = "bar",
                labels = list.Select(d => d.Date.Date == DateTime.Today ? "Bugün" : d.Date.ToString("dd MMM ddd")),
                data = list.Select(d => d.Count),
                colors = list.Select(d => d.Date.Date == DateTime.Today ? "#fd8b00" : "#001e3c") // bugün turuncu
            };

            return View(list);
        }
    }
}