using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.Customers;
using CargoTrack.DTO.DTOs.CustomerDtos;
using Mapster;

namespace CargoTrack.Business.Services.Customers
{
    public class CustomerService(ICustomerRepo _customerRepo) : ICustomerService
    {
        public async Task<PagedResult<ResultCustomerDto>> GetPagedAsync(string? search, int pageNumber, int pageSize)
        {
            var page = await _customerRepo.GetPagedAsync(search, pageNumber, pageSize);
            return page.Map(c => c.Adapt<ResultCustomerDto>());
        }

        public async Task<ResultCustomerDto?> GetByPhoneNumberAsync(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return null;

            var customer = await _customerRepo.GetByPhoneNumberAsync(phoneNumber.Trim());
            return customer?.Adapt<ResultCustomerDto>();
        }
    }
}
