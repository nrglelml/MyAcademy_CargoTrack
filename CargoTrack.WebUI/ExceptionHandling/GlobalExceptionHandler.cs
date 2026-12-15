using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.ExceptionHandling
{
    // Uygulamanın tek global hata yakalama noktası (.NET 8 IExceptionHandler, UseExceptionHandler ile çalışır).
    // - Her hatayı loglar: iş kuralı hataları Warning, beklenmeyenler Error (TraceId ile).
    // - fetch / AJAX isteklerine ProblemDetails JSON'u döner.
    // - Sayfa isteklerinde false döner; UseExceptionHandler "/ErrorPages/Error" adresini çalıştırır
    //   ve ErrorPagesController hata türüne göre 404 / 403 / 400 / 500 sayfasını gösterir.
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> _logger,
                                        IHostEnvironment _environment) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // Kullanıcı sayfayı kapattı / isteği iptal etti: cevap gönderilemez, hata sayılmaz
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogDebug("İstek istemci tarafından iptal edildi: {Path}", httpContext.Request.Path);
                return true;
            }

            var (statusCode, title) = ExceptionMapping.Map(exception);
            var traceId = httpContext.TraceIdentifier;
            var userName = httpContext.User.Identity?.Name ?? "anonim";

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception,
                    "Beklenmeyen hata. TraceId: {TraceId}, {Method} {Path}, Kullanıcı: {UserName}",
                    traceId, httpContext.Request.Method, httpContext.Request.Path, userName);
            }
            else
            {
                _logger.LogWarning("{ExceptionType}: {Message}. TraceId: {TraceId}, {Method} {Path}, Kullanıcı: {UserName}",
                    exception.GetType().Name, exception.Message, traceId,
                    httpContext.Request.Method, httpContext.Request.Path, userName);
            }

            if (!ExceptionMapping.IsApiRequest(httpContext.Request))
                return false;

            // Beklenmeyen hatanın ayrıntısı yalnızca geliştirme ortamında gösterilir
            var detail = statusCode < StatusCodes.Status500InternalServerError
                ? exception.Message
                : _environment.IsDevelopment()
                    ? exception.Message
                    : "İsteğiniz işlenirken bir sorun oluştu. Lütfen daha sonra tekrar deneyin.";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };
            problem.Extensions["traceId"] = traceId;
            problem.Extensions["errors"] = new[] { detail }; // ekranlardaki fetch kodu bu listeyi gösterir

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null,
                                                       "application/problem+json", cancellationToken);
            return true;
        }
    }
}
