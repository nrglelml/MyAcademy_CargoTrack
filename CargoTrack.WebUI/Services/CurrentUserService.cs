using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Repositories.Customers;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.Entity.Entities;
using System.Security.Claims;

namespace CargoTrack.WebUI.Services
{
    public class CurrentUserService(IHttpContextAccessor _httpContextAccessor,
                                    IEmployeeRepo _employeeRepo,
                                    ICustomerRepo _customerRepo) : ICurrentUserService
    {
        private Employee? _employee;
        private bool _employeeLoaded;
        private Guid? _customerId;
        private bool _customerLoaded;
        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;
        public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

        public Guid? UserId =>
             Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        public string? UserName => User?.Identity?.Name;

        public async Task<Guid?> GetBranchIdAsync() => (await GetEmployeeAsync())?.BranchId;

        public async Task<Guid?> GetCustomerIdAsync()
        {
            if (!_customerLoaded)
            {
                _customerId = UserId is { } userId
                    ? (await _customerRepo.GetByAppUserIdAsync(userId))?.Id
                    : null;
                _customerLoaded = true;
            }
            return _customerId;
        }

        public async Task<Guid?> GetEmployeeIdAsync() => (await GetEmployeeAsync())?.Id;

        public bool IsInRole(string role) => User?.IsInRole(role) == true;

        private async Task<Employee?> GetEmployeeAsync()
        {
            if (!_employeeLoaded)
            {
                _employee = UserId is { } userId
                    ? await _employeeRepo.GetByAppUserIdAsync(userId)
                    : null;
                _employeeLoaded = true;
            }
            return _employee;
        }
    }
}
