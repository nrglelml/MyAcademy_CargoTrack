using CargoTrack.Business;
using CargoTrack.Business.Extensions;
using CargoTrack.Business.Mappings;
using CargoTrack.Business.Seed;
using CargoTrack.Business.Services.Abouts;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cargos;
using CargoTrack.Business.Services.Cities;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.Business.Services.Users;
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Extensions;
using CargoTrack.DataAccess.Seed;
using CargoTrack.Entity.Entities;
using CargoTrack.WebUI.Filters;
using CargoTrack.WebUI.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//IOC Container

builder.Services.AddFluentValidationAutoValidation()
                .AddFluentValidationClientsideAdapters()
                .AddValidatorsFromAssembly(typeof(BusinessAssembly).Assembly);


// Repositories
builder.Services.AddDataAccess(builder.Configuration.GetConnectionString("DefaultConnection")!);



//Services
builder.Services.AddBusiness();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddIdentity<AppUser, AppRole>().AddEntityFrameworkStores<AppDbContext>();


builder.Services.ConfigureApplicationCookie(config =>
{
    config.LoginPath = "/Login/Index";
    config.LogoutPath = "/Login/Logout";
    config.AccessDeniedPath = "/ErrorPages/AccessDenied";
    config.Cookie.Name = "CargoTrackCookie";
});


builder.Services.AddControllersWithViews(options =>
{
    // NotFound / Forbidden / BusinessRule hatalarını ilgili hata sayfasına çevirir
    options.Filters.Add<BusinessExceptionFilter>();
});
MapsterConfig.RegisterMappings();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/ErrorPages/ServerError");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 404, 403 vb. durum kodlarında ilgili hata sayfası
app.UseStatusCodePagesWithReExecute("/ErrorPages/Status/{0}");

var turkish = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkish),
    SupportedCultures = [turkish],
    SupportedUICultures = [turkish]
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();



app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
          );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}");


// Migration + başlangıç verisi
using (var scope = app.Services.CreateScope())
{
    var seedOptions = builder.Configuration.GetSection(SeedOptions.SectionName).Get<SeedOptions>() ?? new SeedOptions();

    if (!app.Environment.IsDevelopment())
    {
        seedOptions.SeedSampleData = false;
    }

    var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
    await seeder.SeedAsync(seedOptions);
    if (seedOptions.SeedSampleData)
    {
        var demoSeeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
        await demoSeeder.SeedAsync();
    }
}


app.Run();
