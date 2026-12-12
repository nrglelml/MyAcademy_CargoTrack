namespace CargoTrack.Business.Exceptions
{
    // yetki yok hatası 403
    public class ForbiddenException(string message = "Bu kayda erişim yetkiniz yok.") : BusinessException(message)
    {
    }
}
