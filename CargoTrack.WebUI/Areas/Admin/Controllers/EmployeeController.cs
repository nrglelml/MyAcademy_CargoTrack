using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Employees;
using CargoTrack.Business.Services.TransferCenters;
using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.EmployeeDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class EmployeeController(IEmployeeService _employeeService,
                                    IUserService _userService,
                                    IBranchService _branchService,
                                    ITransferCenterService _transferCenterService) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            return View(await _employeeService.GetAllAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync(includeUsers: true);
            return View(new CreateEmployeeDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEmployeeDto dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _employeeService.CreateAsync(dto);
                    TempData["success"] = "Personel eklendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (BusinessRuleException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await LoadLookupsAsync(includeUsers: true);
            return View(dto);
        }

        public async Task<IActionResult> Update(Guid id)
        {
            await LoadLookupsAsync(includeUsers: false);
            return View(await _employeeService.GetByIdAsync(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateEmployeeDto dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _employeeService.UpdateAsync(dto);
                    TempData["success"] = "Personel bilgileri güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (BusinessRuleException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await LoadLookupsAsync(includeUsers: false);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _employeeService.DeleteAsync(id);
            TempData["success"] = "Personel kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadLookupsAsync(bool includeUsers)
        {
            var branches = await _branchService.GetAllAsync();
            ViewBag.Branches = branches.Where(b => b.IsActive)
                .Select(b => new SelectListItem($"{b.Name} ({b.City?.Name})", b.Id.ToString()))
                .ToList();

            var centers = await _transferCenterService.GetActiveAsync();
            ViewBag.TransferCenters = centers
                .Select(c => new SelectListItem($"{c.Name} ({c.CityName})", c.Id.ToString()))
                .ToList();

            if (includeUsers)
            {
                // Zaten personel olanlar listede gösterilmez
                var employeeUserIds = (await _employeeService.GetAllAsync()).Select(e => e.AppUserId).ToHashSet();
                var users = await _userService.GetAllWithRolesAsync();
                ViewBag.Users = users
                    .Where(u => !employeeUserIds.Contains(u.Id))
                    .OrderBy(u => u.FullName)
                    .Select(u => new SelectListItem($"{u.FullName} ({u.UserName})", u.Id.ToString()))
                    .ToList();
            }
        }
    }
}
