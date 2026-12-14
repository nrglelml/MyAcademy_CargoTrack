using CargoTrack.DataAccess.Common;
using CargoTrack.DTO.DTOs.CustomerDtos;

namespace CargoTrack.Business.Services.Customers
{
    public interface ICustomerService
    {
        Task<PagedResult<ResultCustomerDto>> GetPagedAsync(string? search, int pageNumber, int pageSize);

        // Kargo kabul formunda telefon girilince ad/soyad otomatik dolsun diye. Bulunamazsa null.
        Task<ResultCustomerDto?> GetByPhoneNumberAsync(string phoneNumber);
    }
}
