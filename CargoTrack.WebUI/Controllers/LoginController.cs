using CargoTrack.DTO.DTOs.UserDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.WebUI.Consts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
    public class LoginController(SignInManager<AppUser> _signInManager,
                                 UserManager<AppUser> _userManager) : Controller
    {
        public IActionResult Index(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginUserDto { UserName = TempData["registeredUserName"] as string ?? "" });
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginUserDto loginUserDto, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(loginUserDto);

            var result = await _signInManager.PasswordSignInAsync(loginUserDto.UserName, loginUserDto.Password, false, false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(loginUserDto);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            var user = await _userManager.FindByNameAsync(loginUserDto.UserName);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (userRoles.Contains(Roles.Admin))
            {
                return Redirect("/Admin/Branch/Index");
            }

            if (userRoles.Contains(Roles.Manager))
            {
                return Redirect("/Manager/Dashboard/Index");
            }

            if (userRoles.Contains(Roles.User))
            {
                return Redirect("/User/Dashboard/Index");
            }

            return RedirectToAction("Index", "Default");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Default");
        }

    }
}
