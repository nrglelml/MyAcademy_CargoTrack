using CargoTrack.DataAccess.Common;

namespace CargoTrack.DataAccess.Repositories.Reports
{
    // Performans raporları birden çok tabloyu birlikte sorguladığı için tek bir entity'ye bağlı değildir.
    // Tarih aralığı [from, to): from dahil, to hariç.
    public interface IReportRepo
    {
        Task<List<BranchPerformance>> GetBranchPerformanceAsync(DateTime from, DateTime to, DateTime today);
        Task<List<EmployeePerformance>> GetEmployeePerformanceAsync(DateTime from, DateTime to);
        Task<DeliveryPerformance> GetDeliveryPerformanceAsync(DateTime from, DateTime to);
    }
}
