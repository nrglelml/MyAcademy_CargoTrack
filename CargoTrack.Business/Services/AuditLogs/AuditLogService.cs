using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Repositories.AuditLogs;
using CargoTrack.DTO.DTOs.AuditLogDtos;
using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using Mapster;
using System.Linq.Expressions;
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

        public async Task<PagedResult<ResultAuditLogDto>> GetPagedAsync(AuditLogFilterDto filter)
        {
            var search = string.IsNullOrWhiteSpace(filter.Search) ? null : filter.Search.Trim();
            var entityName = string.IsNullOrWhiteSpace(filter.EntityName) ? null : filter.EntityName;
            var actionType = filter.ActionType;
            var dateFrom = filter.DateFrom?.Date;
            var dateToExclusive = filter.DateTo?.Date.AddDays(1); // bitiş günü dahil

            // Boş bırakılan filtreler koşulu etkilemez; EF tek bir WHERE'e çevirir
            Expression<Func<AuditLog, bool>> predicate = a =>
                (actionType == null || a.ActionType == actionType) &&
                (entityName == null || a.EntityName == entityName) &&
                (search == null || a.UserName.Contains(search) || (a.Description != null && a.Description.Contains(search))) &&
                (dateFrom == null || a.CreatedDate >= dateFrom) &&
                (dateToExclusive == null || a.CreatedDate < dateToExclusive);

            var page = await _auditLogRepo.GetPagedAsync(filter.PageNumber, filter.PageSize, predicate);
            return page.Map(a => a.Adapt<ResultAuditLogDto>());
        }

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
