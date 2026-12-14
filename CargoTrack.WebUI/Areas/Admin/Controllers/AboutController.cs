using CargoTrack.Business.Services.Abouts;
using CargoTrack.DTO.DTOs.AboutDtos;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class AboutController(IAboutService _aboutService) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            return View(await _aboutService.GetFirstAsync());
        }

        public async Task<IActionResult> Create()
        {
            if (await _aboutService.GetFirstAsync() is not null)
                return RedirectToAction(nameof(Index));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAboutDto createAboutDto)
        {
            if (!ModelState.IsValid)
                return View(createAboutDto);

            await _aboutService.CreateAsync(createAboutDto);
            TempData["success"] = "Hakkımızda bilgisi oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            return View(await _aboutService.GetByIdAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateAboutDto updateAbout)
        {
            if (!ModelState.IsValid)
                return View(updateAbout);

            await _aboutService.UpdateAsync(updateAbout);
            TempData["success"] = "Hakkımızda bilgisi güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _aboutService.DeleteAsync(id);
            TempData["success"] = "Hakkımızda bilgisi silindi.";
            return RedirectToAction(nameof(Index));
        }

    }
}
