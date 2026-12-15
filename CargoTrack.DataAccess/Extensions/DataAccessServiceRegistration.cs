using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.Abouts;
using CargoTrack.DataAccess.Repositories.AdditionalServicePrices;
using CargoTrack.DataAccess.Repositories.AuditLogs;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.Repositories.CargoMovements;
using CargoTrack.DataAccess.Repositories.CargoPrices;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Cities;
using CargoTrack.DataAccess.Repositories.Customers;
using CargoTrack.DataAccess.Repositories.Deliveries;
using CargoTrack.DataAccess.Repositories.DeliveryExceptions;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DataAccess.Repositories.Reports;
using CargoTrack.DataAccess.Repositories.TransferCenters;
using CargoTrack.DataAccess.Seed;
using CargoTrack.DataAccess.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CargoTrack.DataAccess.Extensions
{
    public static class DataAccessServiceRegistration
    {
        // DbContext, UnitOfWork, repository'ler ve seed sınıfını kaydeder
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IAboutRepo, AboutRepo>();
            services.AddScoped<ICityRepo, CityRepo>();
            services.AddScoped<IBranchRepo, BranchRepo>();
            services.AddScoped<ITransferCenterRepo, TransferCenterRepo>();
            services.AddScoped<ICustomerRepo, CustomerRepo>();
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<ICargoRepo, CargoRepo>();
            services.AddScoped<ICargoMovementRepo, CargoMovementRepo>();
            services.AddScoped<IDeliveryRepo, DeliveryRepo>();
            services.AddScoped<IDeliveryExceptionRepo, DeliveryExceptionRepo>();
            services.AddScoped<ICargoPriceRepo, CargoPriceRepo>();
            services.AddScoped<IAdditionalServicePriceRepo, AdditionalServicePriceRepo>();
            services.AddScoped<IAuditLogRepo, AuditLogRepo>();
            services.AddScoped<IReportRepo, ReportRepo>();

            services.AddScoped<DbSeeder>();

            return services;
        }
    }
}