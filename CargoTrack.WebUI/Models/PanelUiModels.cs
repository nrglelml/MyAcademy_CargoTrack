using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.WebUI.Models
{
   
    public record PageHeaderModel(string Title, string? Subtitle = null,
                                  string? ActionText = null, string? ActionUrl = null, string ActionIcon = "add");

    public record EmptyStateModel(string Icon, string Title, string? Text = null,
                                  string? ActionText = null, string? ActionUrl = null);

    public record StatCardModel(string Label, string Value, string Icon,
                                string? Hint = null, string Tone = "default", string? Url = null);
    public record CargoStatusBadgeModel(CargoStatus Status, bool IsDelayed = false);
    public record CargoStepsModel(CargoStatus Status,
                                 IEnumerable<CargoStatus> Reached);
}