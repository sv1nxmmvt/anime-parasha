using AnimeService.Core.Entities;

namespace AnimeService.Core.Interfaces;

public interface IWatchHistoryService
{
    Task SaveProgressAsync(string userId, int episodeId, int progressSeconds);
    Task<int> GetProgressAsync(string userId, int episodeId);
    Task<IReadOnlyList<WatchHistory>> GetHistoryAsync(string userId);
    Task<IReadOnlyList<WatchHistory>> GetHistoryByTitleAsync(string userId, int animeTitleId);
}
