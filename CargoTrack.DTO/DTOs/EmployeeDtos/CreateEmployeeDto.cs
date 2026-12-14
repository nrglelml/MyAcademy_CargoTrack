using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.EmployeeDtos
{
    public class CreateEmployeeDto
    {
        public Guid AppUserId { get; set; }
        public EmployeePosition Position { get; set; } = EmployeePosition.Clerk; //gişe personeli
        public DateTime HireDate { get; set; } = DateTime.Today;
        public Guid? BranchId { get; set; } //şube personeli için
        public Guid? TransferCenterId { get; set; } //transfer merkezi personeli için
    }
}
