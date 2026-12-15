using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Reports;
using CargoTrack.DTO.DTOs.ReportDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class ReportController(IReportService _reportService) : BaseAdminController
    {
        public async Task<IActionResult> Index([FromQuery] ReportFilterDto filter)
        {
            try
            {
                return View(await _reportService.GetPerformanceReportAsync(filter));
            }
            catch (BusinessRuleException ex)
            {
                // Geçersiz tarih aralığı: uyarı gösterilip varsayılan döneme (son 30 gün) dönülür
                TempData["error"] = ex.Message;
                return RedirectToAction(nameof(Index), new { });
            }
        }
    }
}
