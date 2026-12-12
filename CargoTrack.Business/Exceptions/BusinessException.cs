namespace CargoTrack.Business.Exceptions
{
    //business katmanının fırlattığı tüm hataların base'i
    public abstract class BusinessException(string message) : Exception(message);
}
