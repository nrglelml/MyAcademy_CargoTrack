using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Rules;
using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.Business.Services.Pricing;
using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.CargoMovements;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Customers;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.DTO.DTOs.Cargos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Mapster;
using System.Linq.Expressions;

namespace CargoTrack.Business.Services.Cargos
{
    public class CargoService(ICargoRepo _cargoRepo,
                              ICustomerRepo _customerRepo,
                              ICargoMovementRepo _movementRepo,
                              ICargoPricingService _pricingService,
                              ITrackingNumberGeneratorService _trackingNumberGenerator,
                              ICargoAccessGuardService _accessGuard,
                              IAuditLogService _auditLogService,
                              ICurrentUserService _currentUser,
                              IUnitOfWork _unitOfWork) : ICargoService
    {
        private const int QueueSize = 20;
        public async Task<CargoTrackingDto?> GetTrackingInfoAsync(string trackCode)
        {
            if (string.IsNullOrWhiteSpace(trackCode))
                return null;

            var cargo = await _cargoRepo.GetByTrackCodeWithDetailsAsync(trackCode.Trim());
            if (cargo is null)
                return null;

            var dto = cargo.Adapt<CargoTrackingDto>();
            dto.MaskedSenderName = MaskFullName(cargo.Sender);
            dto.MaskedReceiverName = MaskFullName(cargo.Receiver);

            return dto;
        }
        public async Task<CargoCreatedDto> CreateAsync(CreateCargoDto dto)
        {
            // Manager her zaman kendi şubesinden kargo kabul eder; formdaki değer dikkate alınmaz
            dto.OriginBranchId = await _accessGuard.ResolveOriginBranchIdAsync(dto.OriginBranchId);
            if (dto.OriginBranchId == dto.DestinationBranchId)
                throw new BusinessRuleException("Gönderici ve varış şubesi aynı olamaz.");

            var now = DateTime.Now;
            var performedBy = _accessGuard.GetPerformingUserId();

            // Fiyat, desi ve tahmini teslim tarihi
            var quote = await _pricingService.CalculateAsync(dto, now);

            // Gönderici / alıcı: telefonla bulunur, yoksa oluşturulur
            var senderId = await FindOrCreateCustomerAsync(
                dto.SenderFirstName, dto.SenderLastName, dto.SenderPhoneNumber, dto.SenderEmail);

            var receiverId = dto.ReceiverPhoneNumber.Trim() == dto.SenderPhoneNumber.Trim()
                ? senderId
                : await FindOrCreateCustomerAsync(
                    dto.ReceiverFirstName, dto.ReceiverLastName, dto.ReceiverPhoneNumber, dto.ReceiverEmail);

            var cargo = new Cargo
            {
                TrackCode = await _trackingNumberGenerator.GenerateAsync(),
                CargoStatus = CargoStatus.Created,
                CargoType = dto.CargoType,
                DeliveryType = dto.DeliveryType,
                AdditionalServices = dto.AdditionalServices.Aggregate(AdditionalService.None, (all, s) => all | s),

                Weight = dto.Weight,
                Width = dto.Width,
                Length = dto.Length,
                Height = dto.Height,
                Desi = quote.Desi,
                ChargeableWeight = quote.ChargeableWeight,
                Price = quote.TotalPrice,

                ShipmentDate = now,
                EstimatedDeliveryDate = quote.EstimatedDeliveryDate,

                ReceiverAddress = dto.ReceiverAddress.Trim(),
                Note = dto.Note,

                SenderId = senderId,
                ReceiverId = receiverId,
                OriginBranchId = dto.OriginBranchId,
                DestinationBranchId = dto.DestinationBranchId,
                CurrentBranchId = dto.OriginBranchId
            };

            await _cargoRepo.AddAsync(cargo);

            // İlk hareket: Oluşturuldu
            await _movementRepo.AddAsync(new CargoMovement
            {
                CargoId = cargo.Id,
                FromStatus = null,
                ToStatus = CargoStatus.Created,
                MovementDate = now,
                Description = "Kargo kaydı oluşturuldu.",
                BranchId = dto.OriginBranchId,
                PerformedByUserId = performedBy
            });

            await _auditLogService.LogAsync(AuditActionType.Create, nameof(Cargo), cargo.Id,
                $"{cargo.TrackCode} takip numaralı kargo oluşturuldu.",
                newValues: new
                {
                    cargo.TrackCode,
                    cargo.OriginBranchId,
                    cargo.DestinationBranchId,
                    cargo.DeliveryType,
                    cargo.AdditionalServices,
                    cargo.Desi,
                    cargo.ChargeableWeight,
                    cargo.Price,
                    cargo.EstimatedDeliveryDate
                });

            // Kargo + müşteriler + hareket + audit tek seferde kaydedilir
            await _unitOfWork.SaveChangesAsync();

            return new CargoCreatedDto
            {
                Id = cargo.Id,
                TrackCode = cargo.TrackCode,
                Price = cargo.Price,
                EstimatedDeliveryDate = cargo.EstimatedDeliveryDate
            };
        }
        public async Task<PagedResult<ResultCargoDto>> GetListAsync(CargoListFilterDto filter)
        {
            var (branchId, customerId) = await _accessGuard.GetListScopeAsync(filter.BranchId);

            var page = await _cargoRepo.GetPagedListAsync(new CargoListQuery
            {
                BranchId = branchId,
                CustomerId = customerId,
                Direction = filter.Direction,
                Statuses = filter.Status is { } status ? [status] : [],
                Search = filter.Search,
                OnlyDelayed = filter.OnlyDelayed,
                OnlyProblems = filter.OnlyProblems,
                Completed = filter.Completed,
                Today = DateTime.Today,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            });

            return page.Map(c => c.Adapt<ResultCargoDto>());
        }

        public async Task<CargoDetailDto> GetDetailAsync(Guid id)
        {
            var cargo = await _cargoRepo.GetDetailByIdAsync(id)
                        ?? throw new NotFoundException("Kargo", id);

            await _accessGuard.EnsureCanViewAsync(cargo);
            var dto = cargo.Adapt<CargoDetailDto>();

            // Teslimat kodunu yalnızca alıcı görür: kurye kapıda bu kodu alıcıdan ister
            var customerId = await _currentUser.GetCustomerIdAsync();
            if (customerId is not null && customerId == cargo.ReceiverId)
                dto.DeliveryCode = cargo.DeliveryCode;

            return dto;

        }

        public async Task<DailyOperationsDto> GetDailyOperationsAsync(Guid? branchId)
        {
            var (scopeBranchId, customerId) = await _accessGuard.GetListScopeAsync(branchId);
            if (customerId is not null)
                throw new ForbiddenException();

            if (scopeBranchId is not { } b)
                return new DailyOperationsDto { RequiresBranchSelection = true };

            var today = DateTime.Today;

            return new DailyOperationsDto
            {
                BranchId = b,

                // Kabul edildi ama henüz şubeden çıkmadı
                AwaitingDispatch = await QueueAsync(c =>
                    c.OriginBranchId == b &&
                    (c.CargoStatus == CargoStatus.Created || c.CargoStatus == CargoStatus.AtOriginBranch)),

                // Şubeye ulaştı (veya teslim edilemedi, hakkı var) → dağıtıma çıkarılmalı
                AwaitingDelivery = await QueueAsync(c =>
                    c.DestinationBranchId == b &&
                    (c.CargoStatus == CargoStatus.AtDestinationBranch ||
                     (c.CargoStatus == CargoStatus.DeliveryFailed &&
                      c.FailedDeliveryAttempts < CargoStatusTransitions.MaxDeliveryAttempts))),

                OutForDelivery = await QueueAsync(c =>
                    c.DestinationBranchId == b && c.CargoStatus == CargoStatus.OutForDelivery),

                AwaitingReturn = await QueueAsync(c =>
                    (c.OriginBranchId == b || c.DestinationBranchId == b) &&
                    c.CargoStatus == CargoStatus.ReturnInProgress),

                DeliveredToday = await QueueAsync(c =>
                    c.DestinationBranchId == b &&
                    c.CargoStatus == CargoStatus.Delivered &&
                    c.DeliveredDate >= today)
            };
        }

        private async Task<CargoQueueDto> QueueAsync(Expression<Func<Cargo, bool>> predicate)
        {
            var page = await _cargoRepo.GetQueueAsync(predicate, QueueSize);
            return new CargoQueueDto
            {
                TotalCount = page.TotalCount,
                Items = page.Items.Select(c => c.Adapt<ResultCargoDto>()).ToList()
            };
        }

        // "Ayşe Yılmaz" → "Ay** Yı****"
        private static string MaskFullName(Customer? customer)
        {
            if (customer is null)
                return "-";

            return string.Join(" ", MaskWord(customer.FirstName), MaskWord(customer.LastName)).Trim();
        }

        private static string MaskWord(string? word)
        {
            if (string.IsNullOrWhiteSpace(word))
                return string.Empty;

            var visible = Math.Min(2, word.Length);
            return word[..visible] + new string('*', word.Length - visible);
        }
        // Kargo kabulü: takip no, fiyat, desi, SLA hesaplanır; müşteriler bulunur/oluşturulur;
        // ilk hareket kaydı ve audit log yazılır.
     
        private async Task<Guid> FindOrCreateCustomerAsync(string firstName, string lastName, string phoneNumber, string? email)
        {
            phoneNumber = phoneNumber.Trim();

            var existing = await _customerRepo.GetByPhoneNumberAsync(phoneNumber);
            if (existing is not null)
                return existing.Id;

            var customer = new Customer
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                PhoneNumber = phoneNumber,
                Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim()
            };

            await _customerRepo.AddAsync(customer);
            return customer.Id;
        }

      
    }
}