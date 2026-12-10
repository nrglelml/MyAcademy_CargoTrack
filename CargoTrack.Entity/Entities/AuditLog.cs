using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{

    // Kim, ne zaman, hangi kayıtta, ne yaptı. İşlem tarihi = CreatedDate.
    // Durum değişikliklerinde eski/yeni değerler JSON olarak tutulur.

    public class AuditLog : BaseEntity
    {
        public Guid? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public AuditActionType ActionType { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
    }
}
