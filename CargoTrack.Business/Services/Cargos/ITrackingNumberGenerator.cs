namespace CargoTrack.Business.Services.Cargos
{
    public interface ITrackingNumberGenerator
    {
        Task<string> GenerateAsync();
    }
}
