using CargoTrack.DataAccess.Common;
using CargoTrack.DTO.DTOs.AuditLogDtos;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Services.AuditLogs
{
    public interface IAuditLogService
    {
        // Audit kaydını hazırlar ama kaydetmez: çağıran servisin SaveChangesAsync'i ile
        // asıl işlemle aynı anda yazılır. İşlem başarısız olursa audit kaydı da oluşmaz.
        Task LogAsync(AuditActionType actionType, string entityName, Guid entityId,
                      string description, object? oldValues = null, object? newValues = null);
        Task<PagedResult<ResultAuditLogDto>> GetPagedAsync(AuditLogFilterDto filter);
    }
}
