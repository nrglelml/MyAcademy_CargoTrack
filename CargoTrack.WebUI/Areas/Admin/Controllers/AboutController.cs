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
            var about = await _aboutService.GetFirstAsync();
            return View(about);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateAboutDto createAboutDto)
        {
            if (!ModelState.IsValid) { 
               return View(createAboutDto);
            }
            await _aboutService.CreateAsync(createAboutDto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(Guid id)
        {
            var about = await _aboutService.GetByIdAsync(id);
            return View(about);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateAboutDto updateAbout)
        {
            if (!ModelState.IsValid)
            {
                return View(updateAbout);
            }
            await _aboutService.UpdateAsync(updateAbout);

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(Guid id)
        {
             await _aboutService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
