using CargoTrack.Business.Services.Cargos;

namespace CargoTrack.WebUI.Helpers
{

    public static class RecentTrackingCookie
    {
        private const string CookieName = "CargoTrack.RecentTracking";
        private const int MaxCount = 5;

        public static List<string> Read(HttpRequest request)
        {
            var value = request.Cookies[CookieName];
            if (string.IsNullOrEmpty(value))
                return [];

            return value.Split('|')
                .Where(TrackingNumberGeneratorService.IsValidFormat)
                .Distinct()
                .Take(MaxCount)
                .ToList();
        }

        // Sorgulanan numarayı listenin başına ekler (en fazla 5 numara, 30 gün)
        public static void Add(HttpContext context, string trackCode)
        {
            var codes = Read(context.Request);
            codes.Remove(trackCode);
            codes.Insert(0, trackCode);

            context.Response.Cookies.Append(CookieName, string.Join('|', codes.Take(MaxCount)), new CookieOptions
            {
                HttpOnly = true,
                Secure = context.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true, // kullanıcının kendi isteğiyle oluşan işlevsel çerez
                Expires = DateTimeOffset.Now.AddDays(30)
            });
        }

        public static void Clear(HttpContext context) => context.Response.Cookies.Delete(CookieName);
    }
}