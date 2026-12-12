using CargoTrack.DTO.DTOs.Cargos;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Services.Cargos
{
    public interface ICargoWorkflowService
    {
        Task<IReadOnlyList<CargoStatus>> GetAllowedNextStatusesAsync(Guid cargoId);

        Task ChangeStatusAsync(ChangeCargoStatusDto dto);

        Task DeliverAsync(DeliverCargoDto dto);

        Task ReportFailedDeliveryAsync(FailedDeliveryDto dto);
    }
}
