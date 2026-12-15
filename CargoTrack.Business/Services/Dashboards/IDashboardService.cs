using CargoTrack.DTO.DTOs.DashboardDtos;

namespace CargoTrack.Business.Services.Dashboards
{
    public interface IDashboardService
    {
        // Yalnızca Admin
        Task<AdminDashboardDto> GetAdminDashboardAsync();

        // Manager için kendi şubesi; Admin branchId ile seçer
        Task<ManagerDashboardDto> GetManagerDashboardAsync(Guid? branchId);

        // Giriş yapan müşterinin kargo özeti
        Task<UserDashboardSummaryDto> GetUserSummaryAsync();
    }
}
