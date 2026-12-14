using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Repositories.Customers
{
    public class CustomerRepo(AppDbContext context) : GenericRepository<Customer>(context), ICustomerRepo
    {
        public async Task<Customer?> GetByAppUserIdAsync(Guid appUserId)
        {
            return await Table
                .AsNoTracking()
                .FirstOrDefaultAsync(x=> x.AppUserId == appUserId);
        }

        public async Task<Customer?> GetByPhoneNumberAsync(string phone)
        {
            return await Table
                .AsNoTracking()
                .FirstOrDefaultAsync (x=> x.PhoneNumber == phone);
        }

        public async Task<PagedResult<Customer>> GetPagedAsync(string? search, int pageNumber, int pageSize)
        {
            IQueryable<Customer> customers = Table.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                customers = customers.Where(c =>
                    (c.FirstName + " " + c.LastName).Contains(term) ||
                    c.PhoneNumber.Contains(term) ||
                    (c.Email != null && c.Email.Contains(term)));
            }

            return await customers
                .OrderBy(c => c.FirstName).ThenBy(c => c.LastName)
                .ToPagedResultAsync(pageNumber, pageSize);
        }
    }
}
