using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.WebUI.Helpers
{
    // Kargo durumlarının ekrandaki renkleri (Bootstrap badge sınıfları)
    public static class CargoStatusUi
    {
        public static string BadgeClass(CargoStatus status) => status switch
        {
            CargoStatus.Created => "bg-secondary",
            CargoStatus.AtOriginBranch => "bg-info text-dark",
            CargoStatus.InTransferCenter => "bg-primary",
            CargoStatus.AtDestinationBranch => "bg-info text-dark",
            CargoStatus.OutForDelivery => "bg-warning text-dark",
            CargoStatus.Delivered => "bg-success",
            CargoStatus.DeliveryFailed => "bg-danger",
            CargoStatus.ReturnInProgress => "bg-dark",
            CargoStatus.ReturnedToSender => "bg-dark",
            _ => "bg-secondary"
        };
    }
}