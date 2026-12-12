using CargoTrack.Business.Exceptions;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.BranchDtos;
using CargoTrack.Entity.Entities;
using Mapster;

namespace CargoTrack.Business.Services.Branches
{
    public class BranchService(IBranchRepo _branchRepo, IUnitOfWork _unitOfWork) : IBranchService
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
