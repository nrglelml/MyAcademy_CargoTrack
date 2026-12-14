using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{
    public class DeliveryExceptionDto
    {
        public DeliveryExceptionReason Reason { get; set; }
        public int AttemptNumber { get; set; }
        public DateTime OccurredAt { get; set; }
        public string? Description { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
    }
}