namespace CargoTrack.DTO.DTOs.BranchDtos
{
    public class CreateBranchDto
    {
        public Guid CityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}