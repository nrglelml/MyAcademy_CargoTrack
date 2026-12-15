using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cities;
using CargoTrack.DTO.DTOs.BranchDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{

    public class BranchController(IBranchService _branchService,
                                  ICityService _cityService) : BaseAdminController
    {

        private async Task GetCitiesAsync()
        {
            var cities = await _cityService.GetAllAsync();

            var sortedCities = cities.OrderBy(x=>x.Name).ToList();

            ViewBag.cities = cities
               .OrderBy(x => x.Name)
               .Select(city => new SelectListItem(city.Name, city.Id.ToString()))
               .ToList();
        }


        public async Task<IActionResult> Index([FromQuery] BranchFilterDto filter)
        {
            await GetCitiesAsync();
            ViewBag.Filter = filter;

            var page = await _branchService.GetPagedAsync(filter);
            return View(page);
        }
        public async Task<IActionResult> Create()
        {
            await GetCitiesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBranchDto branchDto)
        {
            if (!ModelState.IsValid)
            {
                await GetCitiesAsync();
                return View(branchDto);
            }

            await _branchService.CreateAsync(branchDto);
            TempData["success"] = $"{branchDto.Name} eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(Guid id)
        {
            await GetCitiesAsync();
            var branch = await _branchService.GetByIdAsync(id);
            return View(branch);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateBranchDto branchDto)
        {
            if (!ModelState.IsValid)
            {
                await GetCitiesAsync();
                return View(branchDto);
            }

            await _branchService.UpdateAsync(branchDto);
            TempData["success"] = $"{branchDto.Name} güncellendi.";
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _branchService.DeleteAsync(id);
                TempData["success"] = "Şube silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }




    }
}
