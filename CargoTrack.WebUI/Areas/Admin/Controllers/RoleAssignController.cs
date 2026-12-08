using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.UserDtos;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
    public class RoleAssignController(IUserService _userService) : BaseAdminController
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
            ViewBag.fullName = fullName;
            return View(roles);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(List<RoleAssignDto> model)
        {
            await _userService.AssignRolesAsync(model);
            return RedirectToAction(nameof(Index));
        }
    }
}