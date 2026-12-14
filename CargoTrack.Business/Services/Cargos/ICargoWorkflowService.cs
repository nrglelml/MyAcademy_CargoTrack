using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Services.Cargos
{
    public interface ICargoWorkflowService
    {
        Task<IReadOnlyList<CargoStatus>> GetAllowedNextStatusesAsync(Guid cargoId);

        // Dağıtıma çıkışta üretilen teslimat kodunu döner (SMS gönderimi simülasyonu için), diğer durumlarda null
        Task<string?> ChangeStatusAsync(ChangeCargoStatusDto dto);

        Task DeliverAsync(DeliverCargoDto dto);

        Task ReportFailedDeliveryAsync(FailedDeliveryDto dto);
    }
}
