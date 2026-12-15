using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.UserDtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
    public class RegisterController(IUserService _userService) : Controller
    {
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Signup(RegisterUserDto registerUserDto)
        {
            if (!ModelState.IsValid)
            {
                return View(registerUserDto);
            }

            IdentityResult result;
            try
            {
                result = await _userService.RegisterAsync(registerUserDto);
            }
            catch (BusinessRuleException ex)
            {
                
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(registerUserDto);
            }

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return View(registerUserDto);
            }
            TempData["success"] = "Hesabınız oluşturuldu. Şimdi giriş yapabilirsiniz.";
            TempData["registeredUserName"] = registerUserDto.UserName;
            return RedirectToAction("Index", "Login");
        }
    }
}