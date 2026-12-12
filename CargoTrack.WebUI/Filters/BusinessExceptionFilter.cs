using CargoTrack.Business.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CargoTrack.WebUI.Filters
{
    //Business hatalarını sayfaya çevirir
    public class BusinessExceptionFilter(IModelMetadataProvider _metadataProvider,
                                         ILogger<BusinessExceptionFilter> _logger) : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not BusinessException exception)
                return;

            (string viewName, int statusCode) = exception switch
            {
                NotFoundException => ("~/Views/ErrorPages/PageNotFound.cshtml", StatusCodes.Status404NotFound),
                ForbiddenException => ("~/Views/ErrorPages/AccessDenied.cshtml", StatusCodes.Status403Forbidden),
                _ => ("~/Views/ErrorPages/BusinessError.cshtml", StatusCodes.Status400BadRequest)
            };

            _logger.LogWarning("{ExceptionType}: {Message} ({Path})",
                exception.GetType().Name, exception.Message, context.HttpContext.Request.Path);

            context.Result = new ViewResult
            {
                ViewName = viewName,
                StatusCode = statusCode,
                ViewData = new ViewDataDictionary(_metadataProvider, context.ModelState)
                {
                    Model = exception.Message
                }
            };
            context.ExceptionHandled = true;
        }
    }
}
