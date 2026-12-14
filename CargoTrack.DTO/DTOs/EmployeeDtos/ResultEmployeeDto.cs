using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.EmployeeDtos
{
    public class ResultEmployeeDto
    {
        public Guid Id { get; set; }
        public Guid AppUserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public EmployeePosition Position { get; set; }

        // Şube veya transfer merkezi adı (şehriyle)
        public string WorkplaceName { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
