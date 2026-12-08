namespace CargoTrack.DataAccess.Seed
{
    public class SeedOptions
    {
        public const string SectionName = "Seed";

        public AdminUserOptions AdminUser { get; set; } = new();

        /// Örnek şube, müşteri ve kargo verisi eklensin mi?
        public bool SeedSampleData { get; set; } = true;
    }

    public class AdminUserOptions
    {
        public string UserName { get; set; } = "admin";
        public string Email { get; set; } = "admin@cargotrack.local";
        public string Password { get; set; } = "Admin123!";
        public string FirstName { get; set; } = "Sistem";
        public string LastName { get; set; } = "Yöneticisi";
    }
}
