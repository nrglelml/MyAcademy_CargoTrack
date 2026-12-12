using CargoTrack.DTO.DTOs.TransferCenterDtos;

namespace CargoTrack.Business.Services.TransferCenters
{
    public interface ITransferCenterService
    {
        Task<List<ResultTransferCenterDto>> GetAllAsync();

        // Hareket girişinde seçilebilecek merkezler
        Task<List<ResultTransferCenterDto>> GetActiveAsync();
    }
}
