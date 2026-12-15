namespace CargoTrack.WebUI.Models
{
    public class UserMenuViewModel
    {
        public bool IsAuthenticated { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string RoleLabel { get; set; } = string.Empty;

        // Rolüne göre gidebileceği paneller (Admin birden fazla panel görebilir)
        public List<UserMenuLink> Links { get; set; } = [];
    }

    public record UserMenuLink(string Text, string Url, string Icon);
}
