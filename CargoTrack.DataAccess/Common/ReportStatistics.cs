using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DataAccess.Common
{
    // Performans raporlarının ham verileri: tümü veritabanında GROUP BY / COUNT ile hesaplanır

    // Şube bazında dönem içi sayılar
    public record BranchPerformance(
        Guid BranchId,
        string BranchName,
        string CityName,
        int Accepted,          // dönemde şubeden kabul edilen (gönderilen) kargo
        int Delivered,         // dönemde şubeden alıcıya teslim edilen
        int Returned,          // dönemde göndericiye iade edilen (varış şubesi teslim edemedi)
        int LateDelivered,     // dönemde teslim edildi ama tahmini tarihten sonra
        int CurrentlyDelayed,  // şu an gecikmede olan (varış şubesine göre)
        int MovementCount);    // dönemde şubede girilen hareket sayısı (işlem hacmi)

    // Personel bazında dönem içi sayılar
    public record EmployeePerformance(
        Guid EmployeeId,
        string FullName,
        EmployeePosition Position,
        string WorkplaceName,
        int Deliveries,        // teslim ettiği kargo
        int FailedDeliveries,  // teslim edilemedi olarak girdiği deneme
        int MovementCount);    // girdiği hareket sayısı

    // Sistem geneli teslimat göstergeleri
    public record DeliveryPerformance(
        int Delivered,
        int DeliveredOnTime,
        int Returned,
        double? AverageDeliveryHours); // kabulden teslime ortalama süre; teslim yoksa null
}