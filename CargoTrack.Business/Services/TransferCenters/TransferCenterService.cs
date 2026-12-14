using CargoTrack.Business.Exceptions;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DataAccess.Repositories.TransferCenters;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.TransferCenterDtos;
using CargoTrack.Entity.Entities;
using Mapster;

namespace CargoTrack.Business.Services.TransferCenters
{
    public class TransferCenterService(ITransferCenterRepo _transferCenterRepo,
                                       ICargoRepo _cargoRepo,
                                       IEmployeeRepo _employeeRepo,
                                       IUnitOfWork _unitOfWork) : ITransferCenterService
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

        public async Task<UpdateTransferCenterDto> GetByIdAsync(Guid id)
        {
            var center = await _transferCenterRepo.GetByIdAsync(id)
                         ?? throw new NotFoundException("Transfer merkezi", id);
            return center.Adapt<UpdateTransferCenterDto>();
        }

        public async Task CreateAsync(CreateTransferCenterDto dto)
        {
            await _transferCenterRepo.AddAsync(dto.Adapt<TransferCenter>());
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(UpdateTransferCenterDto dto)
        {
            var center = await _transferCenterRepo.GetByIdAsync(dto.Id)
                         ?? throw new NotFoundException("Transfer merkezi", dto.Id);

            // İçinde kargo varken pasife alınırsa o kargolar ilerletilemez
            if (center.IsActive && !dto.IsActive &&
                await _cargoRepo.AnyAsync(c => c.CurrentTransferCenterId == center.Id))
            {
                throw new BusinessRuleException($"{center.Name} içinde kargo bulunduğu için pasife alınamaz.");
            }

            dto.Adapt(center);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var center = await _transferCenterRepo.GetByIdAsync(id)
                         ?? throw new NotFoundException("Transfer merkezi", id);

            if (await _cargoRepo.AnyAsync(c => c.CurrentTransferCenterId == id))
                throw new BusinessRuleException($"{center.Name} içinde kargo bulunduğu için silinemez.");

            if (await _employeeRepo.AnyAsync(e => e.TransferCenterId == id))
                throw new BusinessRuleException($"{center.Name} merkezine bağlı personel bulunduğu için silinemez.");

            _transferCenterRepo.Remove(center); // soft delete
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
