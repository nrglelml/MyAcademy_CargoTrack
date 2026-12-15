using CargoTrack.Business.Mappings;
using CargoTrack.Business.Seed;
using CargoTrack.Business.Services.Abouts;
using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cargos;
using CargoTrack.Business.Services.Cities;
using CargoTrack.Business.Services.Customers;
using CargoTrack.Business.Services.Dashboards;
using CargoTrack.Business.Services.Employees;
using CargoTrack.Business.Services.Prices;
using CargoTrack.Business.Services.Pricing;
using CargoTrack.Business.Services.Reports;
using CargoTrack.Business.Services.TransferCenters;
using CargoTrack.Business.Services.Users;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;

namespace CargoTrack.Business.Extensions
{
    public static class BusinessServiceRegistration
    {
        // Servisleri, FluentValidation kurallarını ve Mapster ayarlarını kaydeder
        public static IServiceCollection AddBusiness(this IServiceCollection services)
        {
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<ICityService, CityService>();
            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<ICargoService, CargoService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITrackingNumberGeneratorService, TrackingNumberGeneratorService>();
            services.AddScoped<ICargoPricingService, CargoPricingService>();
            services.AddScoped<ICargoAccessGuardService, CargoAccessGuardService>();
            services.AddScoped<ICargoWorkflowService, CargoWorkflowService>();
            services.AddScoped<IAuditLogService, AuditLogService>();
            services.AddScoped<ITransferCenterService, TransferCenterService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ICargoPriceService, CargoPriceService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IReportService, ReportService>();

            // Geliştirme ortamı demo verisi (Program.cs açılışta çağırır)
            services.AddScoped<DemoDataSeeder>();

            services.AddFluentValidationAutoValidation()
                    .AddFluentValidationClientsideAdapters()
                    .AddValidatorsFromAssembly(typeof(BusinessAssembly).Assembly);

            MapsterConfig.RegisterMappings();

            return services;
        }
    }
}
