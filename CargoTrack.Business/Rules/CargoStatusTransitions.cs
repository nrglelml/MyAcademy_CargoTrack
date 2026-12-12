using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Rules
{
    // Kargo durum makinesi: hangi durumdan hangi durumlara geçilebileceğini tek yerde tanımlar.
    // Servisler geçişten önce CanTransition ile kontrol eder; ekranlar GetAllowedNextStatuses ile
    // yalnızca geçerli seçenekleri listeler.
    public static class CargoStatusTransitions
    {
        // 3. başarısız teslimat denemesinden sonra kargo otomatik iade sürecine girer
        public const int MaxDeliveryAttempts = 3;

        private static readonly Dictionary<CargoStatus, CargoStatus[]> AllowedTransitions = new()
        {
            [CargoStatus.Created] = [CargoStatus.AtOriginBranch],

            // Aynı şehir içi gönderide transfer merkezine uğramadan varış şubesine gidebilir
            [CargoStatus.AtOriginBranch] = [CargoStatus.InTransferCenter, CargoStatus.AtDestinationBranch],

            // Bir transfer merkezinden başka bir transfer merkezine geçebilir
            [CargoStatus.InTransferCenter] = [CargoStatus.InTransferCenter, CargoStatus.AtDestinationBranch],

            [CargoStatus.AtDestinationBranch] = [CargoStatus.OutForDelivery],

            [CargoStatus.OutForDelivery] = [CargoStatus.Delivered, CargoStatus.DeliveryFailed],

            // Yeniden dağıtıma çıkar veya (alıcı reddetti gibi durumlarda) iadeye alınır
            [CargoStatus.DeliveryFailed] = [CargoStatus.OutForDelivery, CargoStatus.ReturnInProgress],

            [CargoStatus.ReturnInProgress] = [CargoStatus.ReturnedToSender],

            // Son durumlar: buradan çıkış yok
            [CargoStatus.Delivered] = [],
            [CargoStatus.ReturnedToSender] = []
        };

        // Bu durumlara genel "durum değiştir" işlemiyle geçilmez; kendi akışları vardır
        // (teslimat kodu doğrulama, başarısız teslimat kaydı).
        public static readonly CargoStatus[] StatusesWithDedicatedFlow =
            [CargoStatus.Delivered, CargoStatus.DeliveryFailed];

        public static bool CanTransition(CargoStatus from, CargoStatus to)
            => AllowedTransitions.TryGetValue(from, out var targets) && targets.Contains(to);

        public static IReadOnlyList<CargoStatus> GetAllowedNextStatuses(CargoStatus from)
            => AllowedTransitions.TryGetValue(from, out var targets) ? targets : [];

        public static bool IsFinal(CargoStatus status) => GetAllowedNextStatuses(status).Count == 0;
    }
}