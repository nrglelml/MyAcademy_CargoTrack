using CargoTrack.Business.Services.Cargos;
using CargoTrack.WebUI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
    public class DefaultController(ICargoService _cargoService, IQRCodeService _qrCodeService) : Controller
    {
        public IActionResult Index()
        {
            if (TempData["error"] != null)
            {
                ViewBag.error = TempData["error"];
            }
            return View();
        }

        public async Task<IActionResult> CargoDetails(string trackCode)
        {
            var cargo = await _cargoService.GetTrackingInfoAsync(trackCode);

            if (cargo is null)
            {
                TempData["error"] = "Bu Takip Numarasına Ait Bir Kargo Bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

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
    }
}