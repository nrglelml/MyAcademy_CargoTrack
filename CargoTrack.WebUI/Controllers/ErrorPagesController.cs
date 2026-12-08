using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
    [AllowAnonymous]
    public class ErrorPagesController : Controller
    {
        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View(nameof(AccessDenied));
        }

        public IActionResult PageNotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View(nameof(PageNotFound));
        }

        public IActionResult ServerError()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            return View(nameof(ServerError));
        }

        [Route("ErrorPages/Status/{code:int}")]
        public IActionResult Status(int code)
        {
            return code switch
            {
                StatusCodes.Status403Forbidden => AccessDenied(),
                StatusCodes.Status404NotFound => PageNotFound(),
                _ => ServerError()
            };
        }
    }
}