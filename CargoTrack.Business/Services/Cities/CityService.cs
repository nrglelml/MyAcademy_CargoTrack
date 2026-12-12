using CargoTrack.Business.Exceptions;
using CargoTrack.DataAccess.Repositories.Cities;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.CityDtos;
using CargoTrack.Entity.Entities;
using Mapster;

namespace CargoTrack.Business.Services.Cities
{
    public class CityService(ICityRepo _cityRepo, IUnitOfWork _unitOfWork) : ICityService
    {
        public async Task CreateAsync(CreateCityDto createCityDto)
        {
            var city = createCityDto.Adapt<City>();
            await _cityRepo.AddAsync(city);
        }

        public async Task DeleteAsync(Guid id)
        {
            var city = await _cityRepo.GetByIdAsync(id);
            if (city is null)
            {
                throw new NotFoundException("Şehir bulunamadı.");
            }

                _cityRepo.Remove(city);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<ResultCityDto>> GetAllAsync()
        {
            var cities = await _cityRepo.GetAllAsync();
            return cities.Adapt<List<ResultCityDto>>();
        }

        public async Task<UpdateCityDto> GetByIdAsync(Guid id)
        {
            var city = await _cityRepo.GetByIdAsync(id);
            if (city is null)
            {
                throw new NotFoundException("Şehir bulunamadı.");
            }

            return city.Adapt<UpdateCityDto>();
        }

        public async Task UpdateAsync(UpdateCityDto updateCityDto)
        {
            var city= await _cityRepo.GetByIdAsync(updateCityDto.Id);
            if (city is null)
            {
                throw new NotFoundException("Şehir bulunamadı.");
            }
            updateCityDto.Adapt(city);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
