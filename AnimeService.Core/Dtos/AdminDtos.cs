namespace AnimeService.Core.Dtos;

public record DashboardStatistics(int TitlesCount, int EpisodesCount, int UsersCount, int ViewsLast7Days);

public record DailyWatchCount(DateTime Date, int Count);

public record UserAdminListItem(
    string Id,
    string DisplayName,
    string Email,
    DateTime RegisteredAt,
    bool IsAdmin,
    bool IsLockedOut);
