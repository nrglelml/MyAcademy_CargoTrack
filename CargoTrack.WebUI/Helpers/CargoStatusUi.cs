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
        // Takip sayfasındaki ilerleme çubuğu (Gönderi Kabul → Teslimat) için yüzde
        public static int ProgressPercent(CargoStatus status) => status switch
        {
            CargoStatus.Created => 5,
            CargoStatus.AtOriginBranch => 20,
            CargoStatus.InTransferCenter => 45,
            CargoStatus.AtDestinationBranch => 70,
            CargoStatus.OutForDelivery => 85,
            CargoStatus.DeliveryFailed => 85,
            CargoStatus.Delivered => 100,
            CargoStatus.ReturnInProgress => 100,
            CargoStatus.ReturnedToSender => 100,
            _ => 0
        };

        // "Bugün", "Yarın" veya "12 Aralık Cumartesi"
        public static string FriendlyDate(DateTime date)
        {
            var days = (date.Date - DateTime.Today).Days;
            return days switch
            {
                0 => "Bugün",
                1 => "Yarın",
                _ => date.ToString("d MMMM dddd")
            };
        }
    }
}