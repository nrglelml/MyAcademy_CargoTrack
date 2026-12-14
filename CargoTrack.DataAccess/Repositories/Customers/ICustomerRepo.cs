using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Customers
{
   public interface ICustomerRepo:IRepository<Customer>
    {
        // Giriş yapan kullanıcının müşteri kaydı( kargolarım sayfası için)
        Task<Customer?> GetByAppUserIdAsync(Guid appUserId);

        //Kargo oluştururken mevcut müşteriyi telefonla bulmak için

        Task<Customer?> GetByPhoneNumberAsync(string phone);
        Task<PagedResult<Customer>> GetPagedAsync(string? search, int pageNumber, int pageSize);
    }
}
