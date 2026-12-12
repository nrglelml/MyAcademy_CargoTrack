using CargoTrack.DataAccess.Repositories.Abouts;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.AboutDtos;
using CargoTrack.Entity.Entities;
using Mapster;
using System.ComponentModel.DataAnnotations;

namespace CargoTrack.Business.Services.Abouts
{
    public class AboutService(IAboutRepo _aboutRepo, IUnitOfWork _unitOfWork) : IAboutService
    {
        public async Task CreateAsync(CreateAboutDto createAboutDto)
        {
            var about = createAboutDto.Adapt<About>();
            await _aboutRepo.AddAsync(about);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var about=await _aboutRepo.GetByIdAsync(id);
            if (about is null)
            {
                throw new ValidationException("About not found");
            }
           _aboutRepo.Remove(about);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<ResultAboutDto>> GetAllAsync()
        {
            var abouts=await _aboutRepo.GetAllAsync();
            return abouts.Adapt<List<ResultAboutDto>>();
        }

        public async Task<UpdateAboutDto> GetByIdAsync(Guid id)
        {
            var about = await _aboutRepo.GetByIdAsync(id);
            if (about is null)
            {
                throw new ValidationException("About not found");
            }
            return about.Adapt<UpdateAboutDto>();
        }

        public async Task<ResultAboutDto> GetFirstAsync()
        {
            var about = await _aboutRepo.GetFirstAsync();
            return about.Adapt<ResultAboutDto>();
        }

        public async Task UpdateAsync(UpdateAboutDto updateAboutDto)
        {
            var about = await _aboutRepo.GetByIdAsync(updateAboutDto.Id);
            if (about is null)
            {
                throw new ValidationException("About not found");
            }
            updateAboutDto.Adapt(about);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
