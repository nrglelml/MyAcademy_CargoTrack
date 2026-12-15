using CargoTrack.DataAccess.Context;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoTrack.DataAccess.Seed
{
    // Uygulama açılırken migration'ları uygular ve uygulamanın çalışması için gereken sabit veriyi ekler:
    // şehirler, fiyat kuralları, roller ve ilk Admin. Her ortamda (production dahil) çalışır.
    // Örnek / demo verisi burada değil, Business katmanındaki DemoDataSeeder'dadır (iş kurallarını kullanır).
    // Her adım "zaten varsa ekleme" mantığıyla çalışır; tekrar tekrar çalıştırmak güvenlidir.
    public class DbSeeder(AppDbContext _context,
                          UserManager<AppUser> _userManager,
                          RoleManager<AppRole> _roleManager)
    {
        private static readonly string[] RoleNames = ["Admin", "Manager", "User"];

        public async Task SeedAsync(SeedOptions options)
        {
            await _context.Database.MigrateAsync();

            await SeedCitiesAsync();
            await SeedPricesAsync();
            await SeedRolesAsync();
            await SeedAdminAsync(options.AdminUser);
        }
        private async Task SeedPricesAsync()
        {
            if (!await _context.CargoPrices.AnyAsync())
            {
                // Mesafe × teslimat tipi başına fiyat ve SLA kuralı
                _context.CargoPrices.AddRange(
                    Price(DistanceType.SameCity, DeliveryType.Standard, 60m, 1),
                    Price(DistanceType.SameCity, DeliveryType.Express, 90m, 1),
                    Price(DistanceType.SameRegion, DeliveryType.Standard, 80m, 2),
                    Price(DistanceType.SameRegion, DeliveryType.Express, 120m, 1),
                    Price(DistanceType.DifferentRegion, DeliveryType.Standard, 110m, 3),
                    Price(DistanceType.DifferentRegion, DeliveryType.Express, 160m, 2));
            }

            if (!await _context.AdditionalServicePrices.AnyAsync())
            {
                _context.AdditionalServicePrices.AddRange(
                    new AdditionalServicePrice { Service = AdditionalService.Insurance, Price = 40m },
                    new AdditionalServicePrice { Service = AdditionalService.Fragile, Price = 25m },
                    new AdditionalServicePrice { Service = AdditionalService.SmsNotification, Price = 5m });
            }

            await _context.SaveChangesAsync();

            static CargoPrice Price(DistanceType distance, DeliveryType delivery, decimal basePrice, int days) => new()
            {
                DistanceType = distance,
                DeliveryType = delivery,
                BasePrice = basePrice,
                IncludedWeight = 2m,      // ilk 2 kg/desi baz fiyata dahil
                PricePerExtraKg = 12m,
                EstimatedDeliveryDays = days
            };
        }
        private async Task SeedCitiesAsync()
        {
            if (await _context.Cities.AnyAsync())
                return;

            (string Name, Region Region)[] cities =
            [
                ("İstanbul", Region.Marmara), ("Bursa", Region.Marmara), ("Kocaeli", Region.Marmara),
        ("Balıkesir", Region.Marmara), ("Tekirdağ", Region.Marmara),
        ("İzmir", Region.Aegean), ("Aydın", Region.Aegean),
        ("Antalya", Region.Mediterranean), ("Adana", Region.Mediterranean),
        ("Mersin", Region.Mediterranean), ("Hatay", Region.Mediterranean),
        ("Kahramanmaraş", Region.Mediterranean),
        ("Ankara", Region.CentralAnatolia), ("Konya", Region.CentralAnatolia),
        ("Kayseri", Region.CentralAnatolia),
        ("Samsun", Region.BlackSea),
        ("Van", Region.EasternAnatolia),
        ("Gaziantep", Region.SoutheasternAnatolia), ("Şanlıurfa", Region.SoutheasternAnatolia),
        ("Diyarbakır", Region.SoutheasternAnatolia)
            ];

            _context.Cities.AddRange(cities.Select(c => new City { Name = c.Name, Region = c.Region }));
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

            var istanbul = await _context.Cities.FirstAsync(c => c.Name == "İstanbul");
            var ankara = await _context.Cities.FirstAsync(c => c.Name == "Ankara");
            var kocaeli = await _context.Cities.FirstAsync(c => c.Name == "Kocaeli");

            // Şubeler ve transfer merkezi
            var kadikoy = new Branch { Name = "Kadıköy Şubesi", CityId = istanbul.Id, Address = "Caferağa Mah. Moda Cad. No:10", PhoneNumber = "02160000001" };
            var cankaya = new Branch { Name = "Çankaya Şubesi", CityId = ankara.Id, Address = "Kızılay Mah. Atatürk Bul. No:20", PhoneNumber = "03120000002" };
            var gebze = new TransferCenter { Name = "Gebze Transfer Merkezi", CityId = kocaeli.Id, Address = "Gebze OSB" };

            _context.Branches.AddRange(kadikoy, cankaya);
            _context.TransferCenters.Add(gebze);
            await _context.SaveChangesAsync();

            // Kadıköy şube müdürü (Manager rolü + Employee kaydı)
            var managerUser = await EnsureUserAsync("mudur.kadikoy", "mudur.kadikoy@cargotrack.local", "Kerem", "Aydın", "Manager123!", "Manager");
            _context.Employees.Add(new Employee
            {
                AppUserId = managerUser.Id,
                BranchId = kadikoy.Id,
                Position = EmployeePosition.Manager,
                HireDate = DateTime.Today.AddYears(-2)
            });

            // Müşteriler: gönderici sisteme kayıtlı (User rolü), alıcı kayıtsız
            var senderUser = await EnsureUserAsync("ornek.gonderici", "gonderici@cargotrack.local", "Ayşe", "Yılmaz", "User123!", "User");
            var sender = new Customer { FirstName = "Ayşe", LastName = "Yılmaz", PhoneNumber = "05320000001", Email = senderUser.Email, AppUserId = senderUser.Id };
            var receiver = new Customer { FirstName = "Mehmet", LastName = "Demir", PhoneNumber = "05320000002" };
            _context.Customers.AddRange(sender, receiver);
            await _context.SaveChangesAsync();

            // Örnek kargo: Kadıköy → Gebze TM → Çankaya, şu an transfer merkezinde
            var now = DateTime.Now;
            var cargo = new Cargo
            {
                TrackCode = "MYC-2026-849251",
                CargoStatus = CargoStatus.InTransferCenter,
                CargoType = CargoType.Parcel,
                DeliveryType = DeliveryType.Standard,
                AdditionalServices = AdditionalService.Insurance,
                Weight = 2.5m,
                Width = 30m,
                Length = 40m,
                Height = 20m,
                Desi = 8m,               // 30 × 40 × 20 / 3000
                ChargeableWeight = 8m,   // max(2.5, 8)
                Price = 222m,            // 110 + (8 - 2) × 12 + 40 sigorta
                ShipmentDate = now.AddHours(-20),
                EstimatedDeliveryDate = now.AddHours(-20).Date.AddDays(3),
                ReceiverAddress = "Çankaya / Ankara - Kızılay Mah. 1. Sok. No:5 D:3",
                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                OriginBranchId = kadikoy.Id,
                DestinationBranchId = cankaya.Id,
                CurrentTransferCenterId = gebze.Id
            };
            _context.Cargos.Add(cargo);

            _context.CargoMovements.AddRange(
                Movement(cargo.Id, null, CargoStatus.Created, now.AddHours(-20), "Kargo kaydı oluşturuldu.", kadikoy.Id, null, managerUser.Id),
                Movement(cargo.Id, CargoStatus.Created, CargoStatus.AtOriginBranch, now.AddHours(-19), "Kargo şubeye teslim alındı.", kadikoy.Id, null, managerUser.Id),
                Movement(cargo.Id, CargoStatus.AtOriginBranch, CargoStatus.InTransferCenter, now.AddHours(-6), "Transfer merkezine ulaştı.", null, gebze.Id, managerUser.Id));

            await _context.SaveChangesAsync();
        }

        private static CargoMovement Movement(Guid cargoId, CargoStatus? from, CargoStatus to, DateTime date,
                                              string description, Guid? branchId, Guid? transferCenterId, Guid userId) => new()
                                              {
                                                  CargoId = cargoId,
                                                  FromStatus = from,
                                                  ToStatus = to,
                                                  MovementDate = date,
                                                  Description = description,
                                                  BranchId = branchId,
                                                  TransferCenterId = transferCenterId,
                                                  PerformedByUserId = userId
                                              };

        private async Task<AppUser> EnsureUserAsync(string userName, string email, string firstName, string lastName,
                                                    string password, string role)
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

            var result = await _userManager.CreateAsync(user, password);
            EnsureSucceeded(result, $"Örnek kullanıcı ({userName})");

            await _userManager.AddToRoleAsync(user, role);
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