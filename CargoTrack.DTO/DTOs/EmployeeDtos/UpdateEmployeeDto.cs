using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.EmployeeDtos
{
    public class UpdateEmployeeDto
    {
        public Guid Id { get; set; }
        public EmployeePosition Position { get; set; }
        public DateTime HireDate { get; set; }
        public Guid? BranchId { get; set; }
        public Guid? TransferCenterId { get; set; }
        public bool IsActive { get; set; }
    }
}
