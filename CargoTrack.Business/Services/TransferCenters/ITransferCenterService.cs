using CargoTrack.DTO.DTOs.TransferCenterDtos;

namespace CargoTrack.Business.Services.TransferCenters
{
    public interface ITransferCenterService
    {
        Task<List<ResultTransferCenterDto>> GetAllAsync();

        // Hareket girişinde seçilebilecek merkezler
        Task<List<ResultTransferCenterDto>> GetActiveAsync();

        Task<UpdateTransferCenterDto> GetByIdAsync(Guid id);
        Task CreateAsync(CreateTransferCenterDto dto);
        Task UpdateAsync(UpdateTransferCenterDto dto);

        // İçinde kargo bulunan veya bağlı personeli olan merkez silinemez
        Task DeleteAsync(Guid id);


    }
}
