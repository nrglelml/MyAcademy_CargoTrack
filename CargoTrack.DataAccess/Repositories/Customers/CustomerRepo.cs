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
    }
}
