namespace CargoTrack.Business.Services.Cargos
{
    public interface ITrackingNumberGeneratorService
    {
        Task<string> GenerateAsync();
    }
}
