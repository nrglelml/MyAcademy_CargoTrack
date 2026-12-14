using CargoTrack.Business.Exceptions;
using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.BranchDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Mapster;

namespace CargoTrack.Business.Services.Branches
{
    public class BranchService(IBranchRepo _branchRepo, IUnitOfWork _unitOfWork,ICargoRepo _cargoRepo,IEmployeeRepo _employeeRepo) : IBranchService
    {
        public async Task CreateAsync(CreateBranchDto createBranchDto)
        {
            var branch = createBranchDto.Adapt<Branch>();
            await _branchRepo.AddAsync(branch);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var branch = await  _branchRepo.GetByIdAsync(id);
            if (branch is null)
            {
                throw new NotFoundException("Şube bulunamadı.");
            }
            // Süreci bitmemiş  kargosu olan şube silinemez
            var hasActiveCargo = await _cargoRepo.AnyAsync(c =>
                (c.OriginBranchId == id || c.DestinationBranchId == id) &&
                c.CargoStatus != CargoStatus.Delivered &&
                c.CargoStatus != CargoStatus.ReturnedToSender);
            if (hasActiveCargo)
                throw new BusinessRuleException($"{branch.Name} şubesinde süreci devam eden kargolar olduğu için silinemez.");

            if (await _employeeRepo.AnyAsync(e => e.BranchId == id))
                throw new BusinessRuleException($"{branch.Name} şubesine bağlı personel olduğu için silinemez. Önce personeli başka şubeye taşıyın.");

            _branchRepo.Remove(branch);           // soft delete
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<ResultBranchDto>> GetAllAsync()
        {
            var branches = await _branchRepo.GetAllWithCityAsync();
            return branches.Adapt<List<ResultBranchDto>>();
        }

        public async Task<UpdateBranchDto> GetByIdAsync(Guid id)
        {
            var branch=await _branchRepo.GetByIdAsync(id);
            if (branch is null)
            {
                throw new NotFoundException("Şube bulunamadı.");
            }
            return branch.Adapt<UpdateBranchDto>();
        }

        public async Task<PagedResult<ResultBranchDto>> GetPagedAsync(BranchFilterDto filter)
        {
            var page = await _branchRepo.GetPagedWithCityAsync(filter.Search, filter.CityId, filter.PageNumber, filter.PageSize);
            return page.Map(b => b.Adapt<ResultBranchDto>());
        }

        public async Task UpdateAsync(UpdateBranchDto updateBranchDto)
        {
            var branch = await _branchRepo.GetByIdAsync(updateBranchDto.Id);
            if (branch is null)
            {
                throw new NotFoundException("Şube bulunamadı.");
            }
            updateBranchDto.Adapt(branch);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
