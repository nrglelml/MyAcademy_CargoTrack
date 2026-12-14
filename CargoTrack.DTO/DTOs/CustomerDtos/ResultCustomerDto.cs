namespace CargoTrack.DTO.DTOs.CustomerDtos
{
    public class ResultCustomerDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }

        // Sisteme kayıtlı mı (AppUser hesabına bağlı mı)
        public bool HasAccount { get; set; }
    }
}
