using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.AuditLogDtos
{
    public class ResultAuditLogDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; } // işlem tarihi
        public string UserName { get; set; } = string.Empty;
        public AuditActionType ActionType { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
    }
}
