using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Cities;
using CargoTrack.Business.Services.TransferCenters;
using CargoTrack.DTO.DTOs.TransferCenterDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class TransferCenterController(ITransferCenterService _transferCenterService,
                                           ICityService _cityService) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            var centers = await _transferCenterService.GetAllAsync();
            return View(centers);
        }

        public async Task<IActionResult> Create()
        {
            await LoadCitiesAsync();
            return View(new CreateTransferCenterDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTransferCenterDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadCitiesAsync();
                return View(dto);
            }

            await _transferCenterService.CreateAsync(dto);
            TempData["success"] = $"{dto.Name} eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            await LoadCitiesAsync();
            return View(await _transferCenterService.GetByIdAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateTransferCenterDto dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _transferCenterService.UpdateAsync(dto);
                    TempData["success"] = $"{dto.Name} güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (BusinessRuleException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await LoadCitiesAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _transferCenterService.DeleteAsync(id);
                TempData["success"] = "Transfer merkezi silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCitiesAsync()
        {
            var cities = await _cityService.GetAllAsync();
            ViewBag.Cities = cities.OrderBy(c => c.Name)
                                   .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                                   .ToList();
        }
    }
}
