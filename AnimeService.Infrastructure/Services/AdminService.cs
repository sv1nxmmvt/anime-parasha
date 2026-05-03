using AnimeService.Core.Dtos;
using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AnimeDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public AdminService(AnimeDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<DashboardStatistics> GetDashboardStatisticsAsync()
    {
        var titlesCount = await _context.AnimeTitles.CountAsync();
        var episodesCount = await _context.Episodes.CountAsync();
        var usersCount = await _userManager.Users.CountAsync();

        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7).Date;
        var viewsLast7Days = await _context.WatchHistories
            .CountAsync(w => w.WatchedAt >= sevenDaysAgo);

        return new DashboardStatistics(titlesCount, episodesCount, usersCount, viewsLast7Days);
    }

    public async Task<List<DailyWatchCount>> GetWatchHistoryByDayAsync(int days = 7)
    {
        var startDate = DateTime.UtcNow.AddDays(-days).Date;
        var endDate = DateTime.UtcNow.Date.AddDays(1);

        var query = await _context.WatchHistories
            .Where(w => w.WatchedAt >= startDate && w.WatchedAt < endDate)
            .GroupBy(w => w.WatchedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var result = new List<DailyWatchCount>();
        for (int i = days - 1; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddDays(-i).Date;
            var count = query.FirstOrDefault(q => q.Date == date)?.Count ?? 0;
            result.Add(new DailyWatchCount(date, count));
        }

        return result;
    }

    public async Task<List<UserAdminListItem>> GetAllUsersAsync()
    {
        var users = await _userManager.Users
            .OrderByDescending(u => u.RegisteredAt)
            .ToListAsync();

        var result = new List<UserAdminListItem>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var isLockedOut = user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow;

            result.Add(new UserAdminListItem(
                user.Id,
                user.DisplayName,
                user.Email ?? string.Empty,
                user.RegisteredAt,
                roles.Contains("Administrator"),
                isLockedOut));
        }

        return result;
    }

    public async Task<(bool Success, string Error)> ToggleAdminRoleAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return (false, "Пользователь не найден.");

        var isAdmin = await _userManager.IsInRoleAsync(user, "Administrator");
        IdentityResult result;

        if (isAdmin)
        {
            result = await _userManager.RemoveFromRoleAsync(user, "Administrator");
        }
        else
        {
            result = await _userManager.AddToRoleAsync(user, "Administrator");
        }

        return result.Succeeded
            ? (true, string.Empty)
            : (false, string.Join(", ", result.Errors.Select(e => e.Description)));
    }

    public async Task<(bool Success, string Error)> ToggleLockoutAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return (false, "Пользователь не найден.");

        IdentityResult result;
        var isLockedOut = user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow;

        if (isLockedOut)
        {
            result = await _userManager.SetLockoutEndDateAsync(user, null);
        }
        else
        {
            result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        }

        return result.Succeeded
            ? (true, string.Empty)
            : (false, string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}
