using CargoTrack.Business.Exceptions;
using CargoTrack.WebUI.ExceptionHandling;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
    [AllowAnonymous]
    public class ErrorPagesController(IWebHostEnvironment _environment) : Controller
    {
        
        // Hata türüne göre sayfa seçilir; log GlobalExceptionHandler'da yazılmıştır.
        [Route("ErrorPages/Error")]
        public IActionResult Error()
        {
            var exception = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Error;
            Response.StatusCode = ExceptionMapping.Map(exception).StatusCode;

            switch (exception)
            {
                case NotFoundException:
                    return View(nameof(PageNotFound));
                case ForbiddenException:
                    return View(nameof(AccessDenied));
                case BusinessException businessException:
                    return View("BusinessError", businessException.Message);
            }

            // Kullanıcı bu kodu iletirse log kaydı TraceId ile bulunur
            ViewData["TraceId"] = HttpContext.TraceIdentifier;
            if (_environment.IsDevelopment() && exception is not null)
                ViewData["ExceptionDetail"] = exception.ToString();

            return View(nameof(ServerError));
        }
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