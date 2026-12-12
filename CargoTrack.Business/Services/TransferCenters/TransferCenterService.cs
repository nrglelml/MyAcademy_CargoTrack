using CargoTrack.DataAccess.Repositories.TransferCenters;
using CargoTrack.DTO.DTOs.TransferCenterDtos;
using Mapster;

namespace CargoTrack.Business.Services.TransferCenters
{
    public class TransferCenterService(ITransferCenterRepo _transferCenterRepo) : ITransferCenterService
    {
        public async Task<List<ResultTransferCenterDto>> GetAllAsync()
        {
            var centers = await _transferCenterRepo.GetAllWithCityAsync();
            return centers.Adapt<List<ResultTransferCenterDto>>(); // CityName ← City.Name (Mapster flattening)
        }

        public async Task<List<ResultTransferCenterDto>> GetActiveAsync()
        {
            var centers = await _transferCenterRepo.GetAllWithCityAsync();
            return centers.Where(c => c.IsActive).Adapt<List<ResultTransferCenterDto>>();
        }
    }
}
