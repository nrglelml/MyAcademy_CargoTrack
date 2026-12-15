using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.WebUI.Helpers
{
    // Kargo durumlarının ekrandaki renkleri ve metinleri
    public static class CargoStatusUi
    {
        // Paneller (Bootstrap badge sınıfları)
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

        // Herkese açık sayfalar (Tailwind teması): ikon, rozet renkleri ve listedeki sol kenar rengi
        public static (string Icon, string BadgeClass, string BorderClass) PublicStyle(CargoStatus status) => status switch
        {
            CargoStatus.Created or CargoStatus.AtOriginBranch
                => ("inventory_2", "bg-surface-container-high text-primary-container", "border-l-outline-variant"),
            CargoStatus.InTransferCenter
                => ("swap_horiz", "bg-[#fff3e0] text-[#e65100]", "border-l-secondary-container"),
            CargoStatus.AtDestinationBranch
                => ("store", "bg-surface-container-high text-primary-container", "border-l-surface-tint"),
            CargoStatus.OutForDelivery
                => ("local_shipping", "bg-[#e3f2fd] text-[#1565c0]", "border-l-[#1565c0]"),
            CargoStatus.Delivered
                => ("check_circle", "bg-[#e8f5e9] text-[#2e7d32]", "border-l-[#4caf50]"),
            CargoStatus.DeliveryFailed
                => ("error", "bg-[#ffebee] text-[#c62828]", "border-l-[#c62828]"),
            CargoStatus.ReturnInProgress or CargoStatus.ReturnedToSender
                => ("undo", "bg-[#f3e5f5] text-[#6a1b9a]", "border-l-[#6a1b9a]"),
            _ => ("help", "bg-surface-container-high text-primary-container", "border-l-outline-variant")
        };

        // Zaman çizelgesinde olumsuz adımlar (yeşil tik yerine uyarı ikonuyla gösterilir)
        public static bool IsProblemStep(CargoStatus status)
            => status is CargoStatus.DeliveryFailed or CargoStatus.ReturnInProgress or CargoStatus.ReturnedToSender;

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