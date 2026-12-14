using CargoTrack.Business.Services.Prices;
using CargoTrack.DTO.DTOs.PriceDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class PriceController(ICargoPriceService _priceService) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            ViewBag.AdditionalServices = await _priceService.GetAdditionalServicePricesAsync();
            return View(await _priceService.GetRulesAsync());
        }

        public async Task<IActionResult> EditRule(Guid id)
        {
            var rules = await _priceService.GetRulesAsync();
            ViewBag.Rule = rules.First(r => r.Id == id); // başlıkta mesafe/teslimat tipini göstermek için
            return View(await _priceService.GetRuleByIdAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRule(UpdateCargoPriceDto dto)
        {
            if (!ModelState.IsValid)
            {
                var rules = await _priceService.GetRulesAsync();
                ViewBag.Rule = rules.First(r => r.Id == dto.Id);
                return View(dto);
            }

            await _priceService.UpdateRuleAsync(dto);
            TempData["success"] = "Fiyat kuralı güncellendi. Yeni fiyatlar bundan sonra kabul edilen kargolara uygulanır.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditService(Guid id)
        {
            var services = await _priceService.GetAdditionalServicePricesAsync();
            ViewBag.Service = services.First(s => s.Id == id);
            return View(await _priceService.GetAdditionalServicePriceByIdAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(UpdateAdditionalServicePriceDto dto)
        {
            if (!ModelState.IsValid)
            {
                var services = await _priceService.GetAdditionalServicePricesAsync();
                ViewBag.Service = services.First(s => s.Id == dto.Id);
                return View(dto);
            }

            await _priceService.UpdateAdditionalServicePriceAsync(dto);
            TempData["success"] = "Ek hizmet ücreti güncellendi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
