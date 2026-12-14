using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.AuditLogDtos
{
    public class AuditLogFilterDto
    {
        public string? Search { get; set; }          // kullanıcı adı veya açıklama
        public string? EntityName { get; set; }      // Cargo, Employee, CargoPrice ...
        public AuditActionType? ActionType { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
