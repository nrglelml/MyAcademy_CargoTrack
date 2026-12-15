using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class RoleAssignController(IUserService _userService,
                                      IBranchService _branchService) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllWithRolesAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> AssignRole(Guid id)
        {
            var (fullName, roles) = await _userService.GetRoleAssignmentsAsync(id);
            await LoadBranchesAsync(await _userService.GetManagedBranchIdAsync(id));

            ViewBag.fullName = fullName;
            return View(roles);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(List<RoleAssignDto> model, Guid? managerBranchId)
        {
            try
            {
                await _userService.AssignRolesAsync(model, managerBranchId);
                TempData["success"] = "Roller güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                
                ModelState.AddModelError(string.Empty, ex.Message);

                var (fullName, _) = await _userService.GetRoleAssignmentsAsync(model[0].UserId);
                await LoadBranchesAsync(managerBranchId);
                ViewBag.fullName = fullName;
                return View(model);
            }
        }

        private async Task LoadBranchesAsync(Guid? selectedBranchId)
        {
            var branches = await _branchService.GetAllAsync();
            ViewBag.Branches = branches
                .Where(b => b.IsActive)
                .Select(b => new SelectListItem($"{b.Name} ({b.City?.Name})", b.Id.ToString(), b.Id == selectedBranchId))
                .ToList();
        }
    }
}