using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Rules;
using CargoTrack.Business.Services.AuditLogs;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Repositories.CargoMovements;
using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DataAccess.Repositories.Deliveries;
using CargoTrack.DataAccess.Repositories.DeliveryExceptions;
using CargoTrack.DataAccess.Repositories.TransferCenters;
using CargoTrack.DataAccess.UnitOfWorks;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using CargoTrack.Entity.Extensions;

namespace CargoTrack.Business.Services.Cargos
{
    // Kargonun durum akışı. Her işlem: yetki kontrolü → geçiş kuralı → hareket kaydı → audit log,
    // hepsi tek SaveChanges ile.
    public class CargoWorkflowService(ICargoRepo _cargoRepo,
                                     ICargoMovementRepo _movementRepo,
                                     ITransferCenterRepo _transferCenterRepo,
                                     IDeliveryRepo _deliveryRepo,
                                     IDeliveryExceptionRepo _deliveryExceptionRepo,
                                     ICargoAccessGuardService _accessGuard,
                                     ICurrentUserService _currentUser,
                                     IAuditLogService _auditLogService,
                                     IUnitOfWork _unitOfWork) : ICargoWorkflowService
    {
        // Hareket girişi ekranında listelenecek durumlar
        // (Teslim Edildi / Teslim Edilemedi hariç; onların kendi butonları var)
        public async Task<IReadOnlyList<CargoStatus>> GetAllowedNextStatusesAsync(Guid cargoId)
        {
            var cargo = await GetCargoForOperationAsync(cargoId);

            return CargoStatusTransitions.GetAllowedNextStatuses(cargo.CargoStatus)
                .Where(s => !CargoStatusTransitions.StatusesWithDedicatedFlow.Contains(s))
                .Where(s => !IsRetryLimitReached(cargo, s))
                .ToList();
        }

        public async Task<string?> ChangeStatusAsync(ChangeCargoStatusDto dto)
        {
            var cargo = await GetCargoForOperationAsync(dto.CargoId);

            if (CargoStatusTransitions.StatusesWithDedicatedFlow.Contains(dto.NewStatus))
                throw new BusinessRuleException("Teslimat ve başarısız teslimat işlemleri kendi ekranlarından yapılmalıdır.");

            EnsureTransitionAllowed(cargo.CargoStatus, dto.NewStatus);

            if (IsRetryLimitReached(cargo, dto.NewStatus))
                throw new BusinessRuleException(
                    $"Kargo {CargoStatusTransitions.MaxDeliveryAttempts} kez teslim edilemedi; yeniden dağıtıma çıkarılamaz, iade edilmelidir.");

            // Yeni duruma göre kargonun bulunacağı yer
            Guid? branchId = null;
            Guid? transferCenterId = null;

            switch (dto.NewStatus)
            {
                case CargoStatus.AtOriginBranch:
                    branchId = cargo.OriginBranchId;
                    break;

                case CargoStatus.InTransferCenter:
                    var transferCenter = await _transferCenterRepo.GetByIdAsync(dto.TransferCenterId!.Value)
                                         ?? throw new NotFoundException("Transfer merkezi", dto.TransferCenterId.Value);
                    if (!transferCenter.IsActive)
                        throw new BusinessRuleException($"{transferCenter.Name} şu an aktif değil.");
                    if (cargo.CurrentTransferCenterId == transferCenter.Id)
                        throw new BusinessRuleException($"Kargo zaten {transferCenter.Name} merkezinde.");
                    transferCenterId = transferCenter.Id;
                    break;

                case CargoStatus.AtDestinationBranch:
                    branchId = cargo.DestinationBranchId;
                    break;

                case CargoStatus.OutForDelivery:
                    branchId = cargo.DestinationBranchId;
                    // Her dağıtıma çıkışta yeni kod üretilir; eski kod geçersiz olur
                    cargo.DeliveryCode = DeliveryCodeGenerator.Generate();
                    break;

                case CargoStatus.ReturnInProgress:
                    branchId = cargo.CurrentBranchId ?? cargo.DestinationBranchId;
                    break;

                case CargoStatus.ReturnedToSender:
                    branchId = cargo.OriginBranchId;
                    break;
            }

            await ApplyStatusChangeAsync(cargo, dto.NewStatus, branchId, transferCenterId, dto.Description, DateTime.Now);
            await _unitOfWork.SaveChangesAsync();
            return dto.NewStatus == CargoStatus.OutForDelivery ? cargo.DeliveryCode : null;
        }
        // Teslimat kodu doğrulanır, Delivery kaydı oluşturulur
        public async Task DeliverAsync(DeliverCargoDto dto)
        {
            var cargo = await GetCargoForOperationAsync(dto.CargoId);

            if (cargo.CargoStatus != CargoStatus.OutForDelivery)
                throw new BusinessRuleException("Yalnızca dağıtımdaki kargolar teslim edilebilir.");

            var employeeId = await GetEmployeeIdOrThrowAsync();

            if (cargo.DeliveryCode is null || cargo.DeliveryCode != dto.DeliveryCode.Trim())
                throw new BusinessRuleException("Teslimat kodu hatalı. Lütfen alıcıya iletilen 6 haneli kodu girin.");

            var now = DateTime.Now;

            await _deliveryRepo.AddAsync(new Delivery
            {
                CargoId = cargo.Id,
                EmployeeId = employeeId,
                DeliveredAt = now,
                ReceivedByName = dto.ReceivedByName.Trim(),
                IsDeliveryCodeVerified = true
            });

            cargo.DeliveredDate = now;
            cargo.DeliveryCode = null; // Kullanılan kod tekrar kullanılamaz

            await ApplyStatusChangeAsync(cargo, CargoStatus.Delivered, cargo.DestinationBranchId, null,
                $"Teslim alan: {dto.ReceivedByName.Trim()}", now);

            await _unitOfWork.SaveChangesAsync();
        }

        // Başarısız deneme kaydedilir; 3. denemede kargo otomatik iade sürecine alınır
        public async Task ReportFailedDeliveryAsync(FailedDeliveryDto dto)
        {
            var cargo = await GetCargoForOperationAsync(dto.CargoId);

            if (cargo.CargoStatus != CargoStatus.OutForDelivery)
                throw new BusinessRuleException("Yalnızca dağıtımdaki kargolar için başarısız teslimat girilebilir.");

            var employeeId = await GetEmployeeIdOrThrowAsync();
            var now = DateTime.Now;

            cargo.FailedDeliveryAttempts++;
            cargo.DeliveryCode = null;
            var attempt = cargo.FailedDeliveryAttempts;

            await _deliveryExceptionRepo.AddAsync(new DeliveryException
            {
                CargoId = cargo.Id,
                EmployeeId = employeeId,
                Reason = dto.Reason,
                AttemptNumber = attempt,
                OccurredAt = now,
                Description = dto.Description
            });

            await ApplyStatusChangeAsync(cargo, CargoStatus.DeliveryFailed, cargo.DestinationBranchId, null,
                $"{attempt}. teslimat denemesi başarısız: {dto.Reason.GetDisplayName()}", now);

            // Deneme hakkı bittiyse otomatik iade süreci
            if (attempt >= CargoStatusTransitions.MaxDeliveryAttempts)
            {
                await ApplyStatusChangeAsync(cargo, CargoStatus.ReturnInProgress, cargo.DestinationBranchId, null,
                    $"{CargoStatusTransitions.MaxDeliveryAttempts} başarısız teslimat denemesi sonrası otomatik olarak iade sürecine alındı.",
                    now.AddSeconds(1)); // Zaman çizelgesinde sıranın korunması için
            }

            await _unitOfWork.SaveChangesAsync();
        }

        // Ortak adım: durumu ve konumu günceller, hareket ve audit kaydını ekler (kaydetmez)
        private async Task ApplyStatusChangeAsync(Cargo cargo, CargoStatus newStatus,
                                                  Guid? branchId, Guid? transferCenterId,
                                                  string? description, DateTime movementDate)
        {
            var oldStatus = cargo.CargoStatus;

            cargo.CargoStatus = newStatus;
            cargo.CurrentBranchId = branchId;
            cargo.CurrentTransferCenterId = transferCenterId;

            await _movementRepo.AddAsync(new CargoMovement
            {
                CargoId = cargo.Id,
                FromStatus = oldStatus,
                ToStatus = newStatus,
                MovementDate = movementDate,
                Description = string.IsNullOrWhiteSpace(description) ? newStatus.GetDisplayName() : description.Trim(),
                BranchId = branchId,
                TransferCenterId = transferCenterId,
                PerformedByUserId = _accessGuard.GetPerformingUserId()
            });

            await _auditLogService.LogAsync(AuditActionType.StatusChange, nameof(Cargo), cargo.Id,
                $"{cargo.TrackCode}: {oldStatus.GetDisplayName()} → {newStatus.GetDisplayName()}",
                oldValues: new { CargoStatus = oldStatus },
                newValues: new { CargoStatus = newStatus, BranchId = branchId, TransferCenterId = transferCenterId });
        }

        private async Task<Cargo> GetCargoForOperationAsync(Guid cargoId)
        {
            var cargo = await _cargoRepo.GetByIdAsync(cargoId)
                        ?? throw new NotFoundException("Kargo", cargoId);

            await _accessGuard.EnsureCanOperateAsync(cargo);
            return cargo;
        }

        private static void EnsureTransitionAllowed(CargoStatus from, CargoStatus to)
        {
            if (!CargoStatusTransitions.CanTransition(from, to))
                throw new BusinessRuleException(
                    $"'{from.GetDisplayName()}' durumundaki bir kargo '{to.GetDisplayName()}' durumuna geçirilemez.");
        }

        // Deneme hakkı bitmiş kargo tekrar dağıtıma çıkamaz
        private static bool IsRetryLimitReached(Cargo cargo, CargoStatus target)
            => target == CargoStatus.OutForDelivery
               && cargo.CargoStatus == CargoStatus.DeliveryFailed
               && cargo.FailedDeliveryAttempts >= CargoStatusTransitions.MaxDeliveryAttempts;

        private async Task<Guid> GetEmployeeIdOrThrowAsync()
            => await _currentUser.GetEmployeeIdAsync()
               ?? throw new BusinessRuleException("Teslimat işlemleri yalnızca personel hesabıyla yapılabilir.");
    }
}
