using CargoTrack.Business.Rules;
using CargoTrack.Business.Services.Cargos;
using CargoTrack.DataAccess.Repositories.AdditionalServicePrices;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DataAccess.Repositories.CargoPrices;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Cities;
using CargoTrack.DataAccess.Repositories.Customers;
using CargoTrack.DataAccess.Repositories.Employees;
using CargoTrack.DataAccess.Repositories.TransferCenters;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using CargoTrack.Entity.Extensions;
using Microsoft.AspNetCore.Identity;

namespace CargoTrack.Business.Seed
{
    // Geliştirme ortamı için demo verisi: şubeler, transfer merkezleri, personel, müşteriler
    // ve son 45 güne yayılmış ~200 kargo (hareketler, teslimatlar, başarısız denemeler, iadeler).
    // Testlerde kullanılan sabit örnekler de buradadır: mudur.kadikoy, ornek.gonderici ve MYC-2026-849251.
    //
    // Business katmanındadır, çünkü fiyat, desi, mesafe, SLA ve durum geçişi kurallarını
    // gerçek kargo kabulüyle aynı sınıflardan (Rules) kullanır; kurallar kopyalanmaz.
    // Rastgelelik sabit tohumla (seed) yapılır: her kurulumda aynı veri oluşur.
    public class DemoDataSeeder(
        UserManager<AppUser> _userManager,
        ICityRepo _cityRepo,
        IBranchRepo _branchRepo,
        ITransferCenterRepo _transferCenterRepo,
        IEmployeeRepo _employeeRepo,
        ICustomerRepo _customerRepo,
        ICargoRepo _cargoRepo,
        ICargoPriceRepo _cargoPriceRepo,
        IAdditionalServicePriceRepo _additionalServicePriceRepo,
        ITrackingNumberGeneratorService _trackingNumberGenerator,
        IUnitOfWork _unitOfWork)
    {
        // Bu şube varsa demo verisi daha önce eklenmiştir (tekrar çalıştırmak güvenli)
        private const string MarkerBranchName = "Beşiktaş Şubesi";
        private const string EmployeePassword = "Personel123!";
        private const string ManagerPassword = "Manager123!";

        // Sabit örnekler (README ve test adımlarında geçer)
        private const string SampleTrackCode = "MYC-2026-849251";
        private const string SampleUserName = "ornek.gonderici";
        private const string SamplePassword = "User123!";
        private const int CargoCount = 200;
        private const int PeriodDays = 45;

        private readonly Random _random = new(2026);

        // Şube adı → (şehir, kullanıcı adı eki, yoğunluk ağırlığı)
        private static readonly (string Name, string City, string UserKey, int Weight)[] BranchDefinitions =
        [
            ("Kadıköy Şubesi", "İstanbul", "kadikoy", 10),
            ("Beşiktaş Şubesi", "İstanbul", "besiktas", 9),
            ("Çankaya Şubesi", "Ankara", "cankaya", 8),
            ("Keçiören Şubesi", "Ankara", "kecioren", 4),
            ("Bornova Şubesi", "İzmir", "bornova", 6),
            ("Konak Şubesi", "İzmir", "konak", 5),
            ("Nilüfer Şubesi", "Bursa", "nilufer", 4),
            ("Muratpaşa Şubesi", "Antalya", "muratpasa", 4),
            ("Seyhan Şubesi", "Adana", "seyhan", 3),
            ("Selçuklu Şubesi", "Konya", "selcuklu", 3),
            ("Atakum Şubesi", "Samsun", "atakum", 2),
            ("Şahinbey Şubesi", "Gaziantep", "sahinbey", 2)
        ];

        // Transfer merkezi → hizmet verdiği bölgeler
        private static readonly (string Name, string City, string UserKey, Region[] Regions)[] TransferCenterDefinitions =
        [
            ("Gebze Transfer Merkezi", "Kocaeli", "gebze", [Region.Marmara]),
            ("Ankara Transfer Merkezi", "Ankara", "ankara", [Region.CentralAnatolia, Region.BlackSea, Region.EasternAnatolia]),
            ("İzmir Transfer Merkezi", "İzmir", "izmir", [Region.Aegean]),
            ("Adana Transfer Merkezi", "Adana", "adana", [Region.Mediterranean, Region.SoutheasternAnatolia])
        ];

        private static readonly string[] FirstNames =
            ["Ahmet", "Mehmet", "Mustafa", "Ali", "Hüseyin", "Hasan", "İbrahim", "Emre", "Burak", "Can",
             "Zeynep", "Elif", "Fatma", "Ayşe", "Emine", "Merve", "Selin", "Esra", "Deniz", "Ece"];

        private static readonly string[] LastNames =
            ["Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Yıldırım", "Öztürk", "Aydın", "Özdemir",
             "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özkan", "Şimşek"];
        private readonly HashSet<string> _usedNames = ["Ayşe Yılmaz", "Mehmet Demir"];

        // Seed sırasında oluşturulan kayıtlar
        private readonly Dictionary<string, Branch> _branches = [];
        private readonly Dictionary<Guid, City> _branchCities = [];      // şube Id → şehir
        private readonly Dictionary<string, TransferCenter> _transferCenters = [];
        private readonly Dictionary<Guid, Employee> _clerks = [];        // şube Id → gişe personeli
        private readonly Dictionary<Guid, Employee> _couriers = [];      // şube Id → kurye
        private readonly Dictionary<Guid, Employee> _transferStaff = []; // merkez Id → merkez personeli
        private readonly HashSet<string> _trackCodes = [];

        public async Task SeedAsync()
        {
            if (await _branchRepo.AnyAsync(b => b.Name == MarkerBranchName))
                return;

            var cities = (await _cityRepo.GetAllAsync()).ToDictionary(c => c.Name);

            // Tek transaction: bir adım hata verirse yarım demo verisi kalmaz (sonraki açılışta baştan denenir)
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await SeedBranchesAsync(cities);
                await SeedTransferCentersAsync(cities);
                await SeedEmployeesAsync();
                var (customers, sampleSender, sampleReceiver) = await SeedCustomersAsync();
                await SeedCargosAsync(customers, sampleSender, sampleReceiver);
            });
        }

        // ---------------------------------------------------------------- Şubeler ve merkezler

        private async Task SeedBranchesAsync(Dictionary<string, City> cities)
        {
            var existing = (await _branchRepo.GetAllWithCityAsync()).ToDictionary(b => b.Name);

            foreach (var (name, cityName, _, _) in BranchDefinitions)
            {
                if (!existing.TryGetValue(name, out var branch))
                {
                    branch = new Branch
                    {
                        Name = name,
                        CityId = cities[cityName].Id,
                        Address = $"{name.Replace(" Şubesi", "")} Merkez Mah. Cumhuriyet Cad. No:{_random.Next(1, 120)}",
                        PhoneNumber = $"0{_random.Next(212, 499)}{_random.Next(1000000, 9999999)}"
                    };
                    await _branchRepo.AddAsync(branch);
                }

                _branches[name] = branch;
                _branchCities[branch.Id] = cities[cityName]; // mesafe hesabı ve adres için
            }

            await _unitOfWork.SaveChangesAsync();
        }

        private async Task SeedTransferCentersAsync(Dictionary<string, City> cities)
        {
            var existing = (await _transferCenterRepo.GetAllAsync()).ToDictionary(t => t.Name);

            foreach (var (name, cityName, _, _) in TransferCenterDefinitions)
            {
                if (!existing.TryGetValue(name, out var center))
                {
                    center = new TransferCenter { Name = name, CityId = cities[cityName].Id, Address = $"{cityName} Lojistik Bölgesi" };
                    await _transferCenterRepo.AddAsync(center);
                }

                _transferCenters[name] = center;
            }

            await _unitOfWork.SaveChangesAsync();
        }

        // ---------------------------------------------------------------- Personel

        private async Task SeedEmployeesAsync()
        {
            foreach (var (branchName, _, key, _) in BranchDefinitions)
            {
                var branch = _branches[branchName];

                // Önceki sürümün örnek verisinden kalan müdür varsa tekrar eklenmez
                if (!await _employeeRepo.AnyAsync(e => e.BranchId == branch.Id && e.Position == EmployeePosition.Manager))
                    await AddEmployeeAsync($"mudur.{key}", UniqueName(), EmployeePosition.Manager, branch.Id, null, RoleNames.Manager);

                _clerks[branch.Id] = await AddEmployeeAsync($"gise.{key}", UniqueName(), EmployeePosition.Clerk, branch.Id, null, null);
                _couriers[branch.Id] = await AddEmployeeAsync($"kurye.{key}", UniqueName(), EmployeePosition.Courier, branch.Id, null, null);
            }

            foreach (var (centerName, _, key, _) in TransferCenterDefinitions)
            {
                var center = _transferCenters[centerName];
                _transferStaff[center.Id] = await AddEmployeeAsync($"transfer.{key}", UniqueName(), EmployeePosition.TransferStaff, null, center.Id, null);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        // Personel hesabı + Employee kaydı. Yalnızca müdürlere rol verilir (panel erişimi);
        // diğer personel hareket ve teslimat kayıtlarında "işlemi yapan" olarak görünür.
        private async Task<Employee> AddEmployeeAsync(string userName, (string First, string Last) name,
                                                      EmployeePosition position, Guid? branchId, Guid? transferCenterId, string? role)
        {
            var password = position == EmployeePosition.Manager ? ManagerPassword : EmployeePassword;
            var user = await EnsureUserAsync(userName, name.First, name.Last, password, role);

            var employee = new Employee
            {
                AppUserId = user.Id,
                Position = position,
                BranchId = branchId,
                TransferCenterId = transferCenterId,
                HireDate = DateTime.Today.AddDays(-_random.Next(90, 1500))
            };
            await _employeeRepo.AddAsync(employee);
            return employee;
        }

        // Kullanıcı yoksa oluşturur (rol verilirse atar); varsa olduğu gibi döner
        private async Task<AppUser> EnsureUserAsync(string userName, string firstName, string lastName, string password, string? role)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is not null)
                return user;

            user = new AppUser
            {
                UserName = userName,
                Email = $"{userName}@cargotrack.local",
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Demo kullanıcısı ({userName}) oluşturulamadı: " +
                                                    string.Join(", ", result.Errors.Select(e => e.Description)));

            if (role is not null)
                await _userManager.AddToRoleAsync(user, role);

            return user;
        }

        // ---------------------------------------------------------------- Müşteriler
        private (string First, string Last) UniqueName()
        {
            while (true)
            {
                var first = FirstNames[_random.Next(FirstNames.Length)];
                var last = LastNames[_random.Next(LastNames.Length)];
                if (_usedNames.Add($"{first} {last}"))
                    return (first, last);
            }
        }
        private async Task<(List<Customer> Customers, Customer SampleSender, Customer SampleReceiver)> SeedCustomersAsync()
        {
            // Örnek müşteri hesabı (User rolü) ve sisteme kayıtlı olmayan örnek alıcı
            var sampleUser = await EnsureUserAsync(SampleUserName, "Ayşe", "Yılmaz", SamplePassword, RoleNames.User);
            var sampleSender = await GetOrAddCustomerAsync("Ayşe", "Yılmaz", "05320000001", sampleUser);
            var sampleReceiver = await GetOrAddCustomerAsync("Mehmet", "Demir", "05320000002", null);

            var customers = new List<Customer>();

            for (var i = 0; i < 40; i++)
            {
                var (firstName, lastName) = UniqueName();
                var customer = new Customer
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = $"0533{i + 1:0000000}"
                };
                await _customerRepo.AddAsync(customer);
                customers.Add(customer);
            }

            await _unitOfWork.SaveChangesAsync();
            return (customers, sampleSender, sampleReceiver);
        }

        private async Task<Customer> GetOrAddCustomerAsync(string firstName, string lastName, string phoneNumber, AppUser? user)
        {
            var customer = await _customerRepo.GetByPhoneNumberAsync(phoneNumber);
            if (customer is not null)
                return customer;

            customer = new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = user?.Email,
                AppUserId = user?.Id
            };
            await _customerRepo.AddAsync(customer);
            return customer;
        }

        // ---------------------------------------------------------------- Kargolar

        private async Task SeedCargosAsync(List<Customer> customers, Customer demoUserCustomer, Customer sampleReceiver)
        {
            var servicePrices = (await _additionalServicePriceRepo.GetActiveAsync())
                .ToDictionary(p => p.Service, p => p.Price);

            var now = DateTime.Now;
            var kadikoy = _branches["Kadıköy Şubesi"];
            var cankaya = _branches["Çankaya Şubesi"];

            // Sabit örnek kargo: Kadıköy → Çankaya, 6 saat önce Gebze Transfer Merkezi'ne ulaşmış
            _trackCodes.Add(SampleTrackCode); // rastgele kodlar bununla çakışmasın
            if (!await _cargoRepo.TrackCodeExistsAsync(SampleTrackCode))
            {
                var sample = await BuildCargoAsync(kadikoy, cankaya, demoUserCustomer, sampleReceiver, servicePrices, now,
                                                   stopAt: (CargoStatus.InTransferCenter, TimeSpan.FromHours(6)),
                                                   trackCode: SampleTrackCode,
                                                   fixedParcel: (2.5m, 30m, 40m, 20m, DeliveryType.Standard, AdditionalService.Insurance));
                await _cargoRepo.AddAsync(sample);
            }

            var weightedBranches = BranchDefinitions
                .SelectMany(b => Enumerable.Repeat(_branches[b.Name], b.Weight))
                .ToList();

            for (var i = 0; i < CargoCount; i++)
            {
                var origin = weightedBranches[_random.Next(weightedBranches.Count)];
                Branch destination;
                do { destination = weightedBranches[_random.Next(weightedBranches.Count)]; }
                while (destination.Id == origin.Id);

                var sender = customers[_random.Next(customers.Count)];
                var receiver = customers[_random.Next(customers.Count)];

                // İlk kargolar örnek kullanıcıya ait: 6 gönderdiği, 4 kendisine gelen (biri şu an dağıtımda)
                (CargoStatus, TimeSpan)? stopAt = null;
                if (i < 6)
                {
                    sender = demoUserCustomer;
                    origin = kadikoy;
                    if (destination.Id == kadikoy.Id) destination = cankaya;
                }
                else if (i < 10)
                {
                    receiver = demoUserCustomer;
                    destination = kadikoy;
                    if (origin.Id == kadikoy.Id) origin = cankaya;
                    if (i == 6) stopAt = (CargoStatus.OutForDelivery, TimeSpan.FromHours(1));
                }

                var cargo = await BuildCargoAsync(origin, destination, sender, receiver, servicePrices, now, stopAt);
                await _cargoRepo.AddAsync(cargo);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        // stopAt: kargoyu bu durumda, verilen süre önce oraya ulaşmış olarak bırakır (sabit test senaryoları için)
        private async Task<Cargo> BuildCargoAsync(Branch origin, Branch destination, Customer sender, Customer receiver,
                                                  Dictionary<AdditionalService, decimal> servicePrices, DateTime now,
                                                  (CargoStatus Status, TimeSpan Ago)? stopAt = null,
                                                  string? trackCode = null,
                                                  (decimal Weight, decimal Width, decimal Length, decimal Height,
                                                   DeliveryType DeliveryType, AdditionalService Services)? fixedParcel = null)
        {
            // Ölçüler: %30 evrak, kalanı koli
            var isDocument = fixedParcel is null && _random.NextDouble() < 0.3;
            decimal weight, width, length, height;
            if (fixedParcel is { } parcel)
            {
                (weight, width, length, height) = (parcel.Weight, parcel.Width, parcel.Length, parcel.Height);
            }
            else if (isDocument)
            {
                weight = Round1(0.1 + _random.NextDouble() * 0.4);
                (width, length, height) = (25m, 35m, 2m);
            }
            else
            {
                weight = Round1(0.5 + _random.NextDouble() * 14.5);
                width = _random.Next(10, 60);
                length = _random.Next(10, 70);
                height = _random.Next(5, 50);
            }

            var deliveryType = fixedParcel?.DeliveryType
                               ?? (_random.NextDouble() < 0.25 ? DeliveryType.Express : DeliveryType.Standard);
            var services = fixedParcel?.Services ?? AdditionalService.None;
            if (fixedParcel is null)
            {
                if (_random.NextDouble() < 0.20) services |= AdditionalService.Insurance;
                if (!isDocument && _random.NextDouble() < 0.10) services |= AdditionalService.Fragile;
                if (_random.NextDouble() < 0.15) services |= AdditionalService.SmsNotification;
            }

            // Fiyat ve SLA: gerçek kargo kabulüyle aynı kurallar
            var distance = DistanceResolver.Resolve(_branchCities[origin.Id], _branchCities[destination.Id]);
            var rule = await _cargoPriceRepo.GetActiveRuleAsync(distance, deliveryType)
                       ?? throw new InvalidOperationException($"{distance} / {deliveryType} için fiyat kuralı yok.");

            var desi = CargoMeasurement.CalculateDesi(width, length, height);
            var chargeableWeight = CargoMeasurement.CalculateChargeableWeight(weight, desi);
            var servicesPrice = servicePrices.Where(p => services.HasFlag(p.Key)).Sum(p => p.Value);
            var price = Math.Round(rule.BasePrice + Math.Max(0, chargeableWeight - rule.IncludedWeight) * rule.PricePerExtraKg + servicesPrice,
                                   2, MidpointRounding.AwayFromZero);

            // Kabul zamanı: son 45 gün, mesai saatleri, pazar hariç
            var shipmentDate = DateTime.Today.AddDays(-_random.Next(0, PeriodDays)).AddHours(9 + _random.NextDouble() * 9);
            if (shipmentDate.DayOfWeek == DayOfWeek.Sunday) shipmentDate = shipmentDate.AddDays(-1);
            if (shipmentDate > now) shipmentDate = now.AddMinutes(-_random.Next(10, 120));

            var steps = PlanSteps(origin, destination, shipmentDate, receiver);

            // Sabit senaryo: plan istenen duruma kadar alınır ve o adım "Ago" kadar önceye kaydırılır
            if (stopAt is { } stop)
            {
                var stopIndex = steps.FindIndex(s => s.Status == stop.Status);
                if (stopIndex >= 0)
                {
                    var shift = now - stop.Ago - steps[stopIndex].Date;
                    steps = steps.Take(stopIndex + 1).Select(s => s with { Date = s.Date + shift }).ToList();
                    shipmentDate += shift;
                }
            }

            var cargo = new Cargo
            {
                TrackCode = trackCode ?? await NewTrackCodeAsync(),
                CargoType = isDocument ? CargoType.Document : CargoType.Parcel,
                DeliveryType = deliveryType,
                AdditionalServices = services,
                Weight = weight,
                Width = width,
                Length = length,
                Height = height,
                Desi = desi,
                ChargeableWeight = chargeableWeight,
                Price = price,
                ShipmentDate = shipmentDate,
                EstimatedDeliveryDate = SlaCalculator.CalculateEstimatedDeliveryDate(shipmentDate, rule.EstimatedDeliveryDays),
                ReceiverAddress = $"{_branchCities[destination.Id].Name} - {LastNames[_random.Next(LastNames.Length)]} Sok. No:{_random.Next(1, 80)} D:{_random.Next(1, 20)}",
                SenderId = sender.Id,
                ReceiverId = receiver.Id,
                OriginBranchId = origin.Id,
                DestinationBranchId = destination.Id
            };

            ApplySteps(cargo, steps.Where(s => s.Date <= now).ToList());
            return cargo;
        }

        // Kargonun baştan sona planlanan yolculuğu; şu andan sonraki adımlar ApplySteps'te atılır
        private List<PlannedStep> PlanSteps(Branch origin, Branch destination, DateTime shipmentDate, Customer receiver)
        {
            var steps = new List<PlannedStep>();
            var clerk = _clerks[origin.Id];
            var courier = _couriers[destination.Id];
            var t = shipmentDate;

            steps.Add(new(CargoStatus.Created, t, origin.Id, null, clerk, "Kargo kaydı oluşturuldu."));
            t = t.AddMinutes(_random.Next(20, 120));
            steps.Add(new(CargoStatus.AtOriginBranch, t, origin.Id, null, clerk, "Kargo şubeye teslim alındı."));

            // %4: transfer merkezinde takılı kalır (şu an geciken kargolar)
            var stuck = _random.NextDouble() < 0.04;
            // %15: transfer merkezinde fazladan bekler (geç teslim)
            var extraDelayHours = _random.NextDouble() < 0.15 ? _random.Next(24, 60) : 0;

            var originCity = _branchCities[origin.Id];
            var destinationCity = _branchCities[destination.Id];

            if (originCity.Id != destinationCity.Id)
            {
                var originCenter = CenterFor(originCity.Region);
                var destinationCenter = CenterFor(destinationCity.Region);

                t = t.AddHours(_random.Next(4, 10));
                steps.Add(new(CargoStatus.InTransferCenter, t, null, originCenter.Id, _transferStaff[originCenter.Id], $"{originCenter.Name} merkezine ulaştı."));

                if (destinationCenter.Id != originCenter.Id)
                {
                    t = t.AddHours(_random.Next(8, 16));
                    steps.Add(new(CargoStatus.InTransferCenter, t, null, destinationCenter.Id, _transferStaff[destinationCenter.Id], $"{destinationCenter.Name} merkezine aktarıldı."));
                }

                if (stuck)
                    return steps;

                t = t.AddHours(_random.Next(6, 14) + extraDelayHours);
            }
            else
            {
                t = t.AddHours(_random.Next(3, 6) + extraDelayHours);
            }

            steps.Add(new(CargoStatus.AtDestinationBranch, t, destination.Id, null, _clerks[destination.Id], "Varış şubesine ulaştı."));

            // Teslimat sonucu: %82 ilk denemede, %8 ikinci, %4 üçüncü denemede teslim; %6 üç denemede de teslim edilemez → iade
            var roll = _random.NextDouble();
            var failures = roll < 0.82 ? 0 : roll < 0.90 ? 1 : roll < 0.94 ? 2 : CargoStatusTransitions.MaxDeliveryAttempts;

            for (var attempt = 1; ; attempt++)
            {
                t = NextDeliveryRound(t);
                steps.Add(new(CargoStatus.OutForDelivery, t, destination.Id, null, courier, "Kargo dağıtıma çıktı."));
                t = t.AddMinutes(_random.Next(60, 300));

                if (attempt > failures)
                {
                    var receivedBy = _random.NextDouble() < 0.85 ? $"{receiver.FirstName} {receiver.LastName}" : $"{FirstNames[_random.Next(FirstNames.Length)]} (komşu)";
                    steps.Add(new(CargoStatus.Delivered, t, destination.Id, null, courier, $"Teslim alan: {receivedBy}") { ReceivedBy = receivedBy });
                    break;
                }

                var reason = (DeliveryExceptionReason)_random.Next(1, 6);
                steps.Add(new(CargoStatus.DeliveryFailed, t, destination.Id, null, courier,
                              $"{attempt}. teslimat denemesi başarısız: {reason.GetDisplayName()}")
                { Reason = reason, Attempt = attempt });

                if (attempt >= CargoStatusTransitions.MaxDeliveryAttempts)
                {
                    steps.Add(new(CargoStatus.ReturnInProgress, t.AddSeconds(1), destination.Id, null, courier,
                                  $"{CargoStatusTransitions.MaxDeliveryAttempts} başarısız teslimat denemesi sonrası otomatik olarak iade sürecine alındı."));
                    t = t.AddHours(_random.Next(24, 60));
                    steps.Add(new(CargoStatus.ReturnedToSender, t, origin.Id, null, clerk, "Kargo göndericiye iade edildi."));
                    break;
                }
            }

            return steps;
        }

        // Planlanan adımlardan gerçekleşmiş olanları kargoya uygular (durum, konum, hareketler, teslimat kayıtları)
        private static void ApplySteps(Cargo cargo, List<PlannedStep> steps)
        {
            CargoStatus? previous = null;

            foreach (var step in steps)
            {
                // Planlama hatası seed'i bozmasın diye geçişler gerçek durum makinesiyle doğrulanır
                if (previous is { } from && !CargoStatusTransitions.CanTransition(from, step.Status))
                    throw new InvalidOperationException($"Demo verisinde geçersiz geçiş: {from} → {step.Status}");

                cargo.Movements.Add(new CargoMovement
                {
                    FromStatus = previous,
                    ToStatus = step.Status,
                    MovementDate = step.Date,
                    Description = step.Description,
                    BranchId = step.BranchId,
                    TransferCenterId = step.TransferCenterId,
                    PerformedByUserId = step.PerformedBy.AppUserId
                });

                switch (step.Status)
                {
                    case CargoStatus.OutForDelivery:
                        cargo.DeliveryCode = DeliveryCodeGenerator.Generate();
                        break;

                    case CargoStatus.Delivered:
                        cargo.DeliveryCode = null;
                        cargo.DeliveredDate = step.Date;
                        cargo.Delivery = new Delivery
                        {
                            EmployeeId = step.PerformedBy.Id,
                            DeliveredAt = step.Date,
                            ReceivedByName = step.ReceivedBy!,
                            IsDeliveryCodeVerified = true
                        };
                        break;

                    case CargoStatus.DeliveryFailed:
                        cargo.DeliveryCode = null;
                        cargo.FailedDeliveryAttempts = step.Attempt;
                        cargo.DeliveryExceptions.Add(new DeliveryException
                        {
                            EmployeeId = step.PerformedBy.Id,
                            Reason = step.Reason!.Value,
                            AttemptNumber = step.Attempt,
                            OccurredAt = step.Date,
                            Description = step.Description
                        });
                        break;
                }

                cargo.CargoStatus = step.Status;
                cargo.CurrentBranchId = step.BranchId;
                cargo.CurrentTransferCenterId = step.TransferCenterId;
                previous = step.Status;
            }
        }

        // Dağıtım turları: sabah 09:00–10:30 ve öğlen 13:00–14:00; pazar dağıtım yapılmaz
        private DateTime NextDeliveryRound(DateTime after)
        {
            var candidate = after.Hour < 9
                ? after.Date.AddHours(9).AddMinutes(_random.Next(0, 90))
                : after.Hour < 13
                    ? after.Date.AddHours(13).AddMinutes(_random.Next(0, 60))
                    : after.Date.AddDays(1).AddHours(9).AddMinutes(_random.Next(0, 90));

            if (candidate.DayOfWeek == DayOfWeek.Sunday)
                candidate = candidate.Date.AddDays(1).AddHours(9).AddMinutes(_random.Next(0, 90));

            return candidate;
        }

        private TransferCenter CenterFor(Region region)
        {
            var definition = TransferCenterDefinitions.First(t => t.Regions.Contains(region));
            return _transferCenters[definition.Name];
        }

        private async Task<string> NewTrackCodeAsync()
        {
            // Generator veritabanına bakar; henüz kaydedilmemiş bu partideki kodlarla çakışma ayrıca kontrol edilir
            string code;
            do { code = await _trackingNumberGenerator.GenerateAsync(); }
            while (!_trackCodes.Add(code));
            return code;
        }

        private static decimal Round1(double value) => Math.Round((decimal)value, 1);

        private record PlannedStep(CargoStatus Status, DateTime Date, Guid? BranchId, Guid? TransferCenterId,
                                   Employee PerformedBy, string Description)
        {
            public string? ReceivedBy { get; init; }
            public DeliveryExceptionReason? Reason { get; init; }
            public int Attempt { get; init; }
        }
    }
}