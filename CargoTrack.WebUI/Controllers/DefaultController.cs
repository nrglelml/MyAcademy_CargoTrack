using CargoTrack.Business.Services.Abouts;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cargos;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.WebUI.Helpers;
using CargoTrack.WebUI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
    public class DefaultController(ICargoService _cargoService, IQRCodeService _qrCodeService, IBranchService _branchService,
                               IAboutService _aboutService) : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            ViewBag.Error = TempData["error"];
            ViewBag.TrackCode = TempData["trackCode"];

            var recent = new List<CargoTrackingDto>();
            foreach (var code in RecentTrackingCookie.Read(Request))
            {
                var cargo = await _cargoService.GetTrackingInfoAsync(code);
                if (cargo is not null)
                    recent.Add(cargo);
            }

            return View(recent);
        }

        public async Task<IActionResult> CargoDetails(string trackCode)
        {
            var normalized = trackCode?.Trim().ToUpperInvariant();

            // Biçim yanlışsa veritabanına hiç gidilmez; kullanıcıya doğru biçim gösterilir
            if (!TrackingNumberGeneratorService.IsValidFormat(normalized))
            {
                TempData["error"] = "Takip numarası MYC-2026-849251 biçiminde olmalıdır.";
                TempData["trackCode"] = trackCode;
                return RedirectToAction(nameof(Index));
            }

            var cargo = await _cargoService.GetTrackingInfoAsync(normalized!);
            if (cargo is null)
            {
                TempData["error"] = "Bu takip numarasına ait bir kargo bulunamadı.";
                TempData["trackCode"] = normalized;
                return RedirectToAction(nameof(Index));
            }

            RecentTrackingCookie.Add(HttpContext, cargo.TrackCode);
            return View(cargo);
        }

        // Takip sayfasının QR kodu (PNG). Telefonla okutulunca bu kargonun takip sayfası açılır.
        // Kargonun var olup olmadığına bakılmaz: QR yalnızca adresi içerir, böylece bu uç nokta
        // "hangi takip numaraları var" sorusuna cevap vermez. Biçim kontrolü gereksiz üretimi engeller.
        [ResponseCache(Duration = 86400)] // aynı numaranın QR'ı değişmez, tarayıcı 1 gün önbellekte tutar
        public IActionResult QrCode(string trackCode)
        {
            if (!TrackingNumberGeneratorService.IsValidFormat(trackCode))
                return NotFound();

            var trackingUrl = Url.Action(nameof(CargoDetails), "Default", new { trackCode }, Request.Scheme)!;
            return File(_qrCodeService.GeneratePng(trackingUrl), "image/png");
        }

        public async Task<IActionResult> Branches(Guid? cityId)
        {
            var activeBranches = (await _branchService.GetAllAsync())
                .Where(b => b.IsActive)
                .ToList();

            // Şehir filtresi yalnızca şubesi olan şehirleri listeler
            ViewBag.Cities = activeBranches
                .Select(b => b.City)
                .DistinctBy(c => c.Id)
                .OrderBy(c => c.Name)
                .ToList();
            ViewBag.SelectedCityId = cityId;

            var branches = activeBranches
                .Where(b => cityId is null || b.CityId == cityId)
                .OrderBy(b => b.City.Name).ThenBy(b => b.Name)
                .ToList();

            return View(branches);
        }

        public async Task<IActionResult> About()
        {
            return View(await _aboutService.GetFirstAsync());
        }
    }
}