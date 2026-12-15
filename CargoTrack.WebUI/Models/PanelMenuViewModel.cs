namespace CargoTrack.WebUI.Models
{
    public class PanelMenuViewModel
    {
        public string PanelTitle { get; set; } = string.Empty;
        public string HomeUrl { get; set; } = "/";
        public List<PanelMenuSection> Sections { get; set; } = [];
    }

    public record PanelMenuSection(string? Header, List<PanelMenuItem> Items);

    public record PanelMenuItem(string Text, string Icon, string Url, bool IsActive);
}
