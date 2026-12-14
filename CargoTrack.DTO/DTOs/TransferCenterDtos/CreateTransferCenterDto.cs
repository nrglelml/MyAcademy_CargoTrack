namespace CargoTrack.DTO.DTOs.TransferCenterDtos
{
    public class CreateTransferCenterDto
    {
        public string Name { get; set; } = string.Empty;
        public Guid CityId { get; set; }
        public string? Address { get; set; }
    }
}