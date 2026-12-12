namespace CargoTrack.Business.Exceptions
{
    // iş kuralı hatası
    public class BusinessRuleException(string message) : BusinessException(message)
    {
    }
}
