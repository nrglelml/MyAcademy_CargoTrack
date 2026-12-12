using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Repositories.AuditLogs;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CargoTrack.Business.Services.AuditLogs
{
    public class AuditLogService(IAuditLogRepo _auditLogRepo,
                                   ICurrentUserService _currentUser) : IAuditLogService
    {
        // Enum'lar sayı yerine ad olarak yazılsın: {"CargoStatus":"InTransferCenter"}
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            Converters = { new JsonStringEnumConverter() },
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Türkçe karakterler okunur kalsın
        };

        public async Task LogAsync(AuditActionType actionType, string entityName, Guid entityId,
                                   string description, object? oldValues = null, object? newValues = null)
        {
            await _auditLogRepo.AddAsync(new AuditLog
            {
                UserId = _currentUser.UserId,
                UserName = _currentUser.UserName ?? "Sistem",
                ActionType = actionType,
                EntityName = entityName,
                EntityId = entityId.ToString(),
                Description = description,
                OldValues = oldValues is null ? null : JsonSerializer.Serialize(oldValues, JsonOptions),
                NewValues = newValues is null ? null : JsonSerializer.Serialize(newValues, JsonOptions)
            });
        }
    }
}
