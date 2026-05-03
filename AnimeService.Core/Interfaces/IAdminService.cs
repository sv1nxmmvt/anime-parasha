using AnimeService.Core.Dtos;

namespace AnimeService.Core.Interfaces;

public interface IAdminService
{
    Task<DashboardStatistics> GetDashboardStatisticsAsync();
    Task<List<DailyWatchCount>> GetWatchHistoryByDayAsync(int days = 7);
    Task<List<UserAdminListItem>> GetAllUsersAsync();
    Task<(bool Success, string Error)> ToggleAdminRoleAsync(string userId);
    Task<(bool Success, string Error)> ToggleLockoutAsync(string userId);
}
