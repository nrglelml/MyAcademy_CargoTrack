using CargoTrack.DataAccess.Context;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Seed
{
    public class DbSeeder(AppDbContext _context,
                          UserManager<AppUser> _userManager,
                          RoleManager<AppRole> _roleManager)
    {
        private static readonly string[] RoleNames = ["Admin", "Manager", "User"];

        public async Task SeedAsync(SeedOptions options)
        {
            await _context.Database.MigrateAsync();

            await SeedCitiesAsync();
            await SeedRolesAsync();
            await SeedAdminAsync(options.AdminUser);

            if (options.SeedSampleData)
            {
                await SeedSampleDataAsync();
            }
        }

        private async Task SeedCitiesAsync()
        {
            if (await _context.Cities.AnyAsync())
                return;

            string[] cityNames =
            [
                "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Adana", "Konya",
                "Şanlıurfa", "Gaziantep", "Kocaeli", "Mersin", "Diyarbakır", "Hatay",
                "Kayseri", "Samsun", "Balıkesir", "Kahramanmaraş", "Van", "Aydın", "Tekirdağ"
            ];

            _context.Cities.AddRange(cityNames.Select(name => new City { Name = name }));
            await _context.SaveChangesAsync();
        }

        private async Task SeedRolesAsync()
        {
            // RoleManager NormalizedName'i doldurur; AddRange ile eklenince boş kalıyordu
            foreach (var roleName in RoleNames)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new AppRole { Name = roleName });
                }
            }
        }

        private async Task SeedAdminAsync(AdminUserOptions admin)
        {
            var user = await _userManager.FindByNameAsync(admin.UserName);

            if (user is null)
            {
                user = new AppUser
                {
                    UserName = admin.UserName,
                    Email = admin.Email,
                    FirstName = admin.FirstName,
                    LastName = admin.LastName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, admin.Password);
                EnsureSucceeded(result, "Admin kullanıcısı");
            }

            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.AddToRoleAsync(user, "Admin");
            }
        }

        private async Task SeedSampleDataAsync()
        {
            if (await _context.Cargos.AnyAsync())
                return;

            if (!await _context.Branches.AnyAsync())
            {
                var istanbul = await _context.Cities.FirstAsync(c => c.Name == "İstanbul");
                var ankara = await _context.Cities.FirstAsync(c => c.Name == "Ankara");

                _context.Branches.AddRange(
                    new Branch { Name = "Kadıköy Şubesi", CityId = istanbul.Id },
                    new Branch { Name = "Çankaya Şubesi", CityId = ankara.Id });

                await _context.SaveChangesAsync();
            }

            var branches = await _context.Branches.OrderBy(b => b.Name).Take(2).ToListAsync();
            if (branches.Count < 2)
                return;

            var sender = await EnsureSampleUserAsync("ornek.gonderici", "gonderici@cargotrack.local", "Ayşe", "Yılmaz");
            var receiver = await EnsureSampleUserAsync("ornek.alici", "alici@cargotrack.local", "Mehmet", "Demir");

            _context.Cargos.Add(new Cargo
            {
                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                OriginBranchId = branches[0].Id,
                DestinationBranchId = branches[1].Id,
                TrackCode = "CT202609081234",
                ShipmentDate = DateTime.Now,
                EstimatedArrivalDate = DateTime.Now.AddDays(2),
                Weight = 2.5,
                CargoType = CargoType.Standart,
                CargoStatus = CargoStatus.DispatchedFromTransferCenter
            });

            await _context.SaveChangesAsync();
        }

        private async Task<AppUser> EnsureSampleUserAsync(string userName, string email, string firstName, string lastName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is not null)
                return user;

            user = new AppUser
            {
                UserName = userName,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, "User123!");
            EnsureSucceeded(result, $"Örnek kullanıcı ({userName})");

            await _userManager.AddToRoleAsync(user, "User");
            return user;
        }

        private static void EnsureSucceeded(IdentityResult result, string what)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"{what} oluşturulamadı: {errors}");
            }
        }
    }
}