using CargoTrack.Business.Exceptions;

namespace CargoTrack.WebUI.ExceptionHandling
{
    // Hata türü → HTTP durum kodu. Hem JSON cevabı hem hata sayfası seçimi bunu kullanır.
    public static class ExceptionMapping
    {
        public static (int StatusCode, string Title) Map(Exception? exception) => exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Yetkisiz işlem"),
            BusinessException => (StatusCodes.Status400BadRequest, "İşlem gerçekleştirilemedi"),
            _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu")
        };

        // fetch / AJAX istekleri JSON cevap bekler; tarayıcıda sayfa gezintisi ise hata sayfası
        public static bool IsApiRequest(HttpRequest request)
        {
            if (request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
                return true;

            if (request.Headers.XRequestedWith == "XMLHttpRequest")
                return true;

            // Tarayıcı, sayfa gezintisi dışındaki isteklere (fetch) "cors" / "same-origin" yazar
            var fetchMode = request.Headers["Sec-Fetch-Mode"].ToString();
            return fetchMode.Length > 0 && fetchMode != "navigate";
        }
    }
}
