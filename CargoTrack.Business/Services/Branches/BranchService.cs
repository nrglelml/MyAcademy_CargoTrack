using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DTO.DTOs.AboutDtos;
using CargoTrack.DTO.DTOs.BranchDtos;
using CargoTrack.Entity.Entities;
using Mapster;
using System.ComponentModel.DataAnnotations;

namespace CargoTrack.Business.Services.Branches
{
    public class BranchService(IBranchRepo _branchRepo) : IBranchService
    {
        public async Task CreateAsync(CreateBranchDto createBranchDto)
        {
            var branch = createBranchDto.Adapt<Branch>();
            await _branchRepo.CreateAsync(branch);
        }

        public async Task DeleteAsync(Guid id)
        {
            var branch = await  _branchRepo.GetByIdAsync(id);
            if (branch is null)
            {
                throw new ValidationException("Branch not found");
            }
            await _branchRepo.DeleteAsync(branch);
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
                throw new ValidationException("Branch not found");
            }
            return branch.Adapt<UpdateBranchDto>();
        }

        public async Task UpdateAsync(UpdateBranchDto updateBranchDto)
        {
            var branch=updateBranchDto.Adapt<Branch>();
            await _branchRepo.UpdateAsync(branch);
        }
    }
}
