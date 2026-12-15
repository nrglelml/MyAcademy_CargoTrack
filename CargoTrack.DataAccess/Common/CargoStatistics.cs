using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DataAccess.Common
{
    public record CargoStatistics(
        int Total,
        int Active,           // süreci devam eden (teslim / iade edilmemiş)
        int Delayed,          // tahmini teslim tarihi geçmiş ve hâlâ aktif
        int Problems,         // geciken + teslim edilemeyen + iade sürecindeki
        int Delivered,
        int DeliveredOnTime,  // tahmini teslim tarihinde veya önce teslim edilen
        int Returned,
        int AcceptedToday,    // bugün kabul edilen (şube verilirse: o şubeden çıkan)
        int DeliveredToday);

    public record StatusCount(CargoStatus Status, int Count);

    public record DailyCount(DateTime Day, int Count);

    public record BranchCount(Guid BranchId, string BranchName, string CityName, int Count);

    public record CustomerCargoStatistics(int ActiveSent, int ActiveIncoming, int Completed);
}
