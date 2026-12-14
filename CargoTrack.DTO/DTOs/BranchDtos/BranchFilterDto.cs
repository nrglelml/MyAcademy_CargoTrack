namespace CargoTrack.DTO.DTOs.BranchDtos
{
    public class BranchFilterDto
    {
        public string? Search { get; set; }
        public Guid? CityId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
