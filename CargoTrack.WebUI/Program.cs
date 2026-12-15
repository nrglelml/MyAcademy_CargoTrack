using CargoTrack.Business;
using CargoTrack.Business.Extensions;
using CargoTrack.Business.Mappings;
using CargoTrack.Business.Seed;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Extensions;
using CargoTrack.DataAccess.Seed;
using CargoTrack.Entity.Entities;
using CargoTrack.WebUI.ExceptionHandling;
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
// Takip sayfası ve kargo etiketi için QR kod (durumsuz, tek örnek yeterli)
builder.Services.AddSingleton<IQRCodeService, QRCodeService>();

builder.Services.AddIdentity<AppUser, AppRole>().
    AddEntityFrameworkStores<AppDbContext>().
    AddErrorDescriber<TurkishIdentityErrorDescriber>(); // kayıt formundaki Identity hataları Türkçe


builder.Services.ConfigureApplicationCookie(config =>
{
    config.LoginPath = "/Login/Index";
    config.LogoutPath = "/Login/Logout";
    config.AccessDeniedPath = "/ErrorPages/AccessDenied";
    config.Cookie.Name = "CargoTrackCookie";
});


builder.Services.AddControllersWithViews(options =>
{
    // doğrulamayı yalnızca FluentValidation yapsın; mesajlar Türkçe gelsin.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    // Model bağlama hataları (ör. şehir seçilmeden gönderilen Guid alanı) İngilizce yerine Türkçe
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Bu alan boş bırakılamaz.");
    messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"'{value}' geçerli bir değer değil.");
    messages.SetMissingBindRequiredValueAccessor(_ => "Bu alan zorunludur.");
    messages.SetValueIsInvalidAccessor(_ => "Geçerli bir değer girin.");
    messages.SetValueMustBeANumberAccessor(_ => "Bu alana bir sayı girilmelidir.");
    messages.SetUnknownValueIsInvalidAccessor(_ => "Geçerli bir değer girin.");
});

// Global hata yönetimi: tüm yakalanmayan hatalar GlobalExceptionHandler'dan geçer (loglama + JSON / hata sayfası)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();




MapsterConfig.RegisterMappings();

var app = builder.Build();

// Global hata yakalama her ortamda açık (geliştirmede 500 sayfası hata ayrıntısını da gösterir).
// Sayfa isteklerinde /ErrorPages/Error çalışır; fetch isteklerine GlobalExceptionHandler JSON döner.
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    ExceptionHandlingPath = "/ErrorPages/Error",
    // NotFoundException için hata sayfası 404 döner; bu ayar olmadan .NET 404 cevabını
    // "hata sayfası bulunamadı" sayıp orijinal hatayı tekrar fırlatır
    AllowStatusCode404Response = true
});

if (!app.Environment.IsDevelopment())
{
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
