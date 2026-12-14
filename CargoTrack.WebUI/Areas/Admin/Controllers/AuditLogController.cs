using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.DTO.DTOs.AuditLogDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class AuditLogController(IAuditLogService _auditLogService) : BaseAdminController
    {
        //log işlemleri değiştirelemez ve silinemez, servisten kaydediliyor
        public async Task<IActionResult> Index([FromQuery] AuditLogFilterDto filter)
        {
            ViewBag.Filter = filter;
            return View(await _auditLogService.GetPagedAsync(filter));
        }
    }
}
