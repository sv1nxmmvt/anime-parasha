using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class WatchHistoryService : IWatchHistoryService
{
    private readonly AnimeDbContext _context;

    public WatchHistoryService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task SaveProgressAsync(string userId, int episodeId, int progressSeconds)
    {
        var entry = await _context.WatchHistories
            .FirstOrDefaultAsync(w => w.UserId == userId && w.EpisodeId == episodeId);

        if (entry != null)
        {
            entry.ProgressSeconds = progressSeconds;
            entry.WatchedAt = DateTime.UtcNow;
        }
        else
        {
            entry = new WatchHistory
            {
                UserId = userId,
                EpisodeId = episodeId,
                ProgressSeconds = progressSeconds
            };
            _context.WatchHistories.Add(entry);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<int> GetProgressAsync(string userId, int episodeId)
    {
        var entry = await _context.WatchHistories
            .FirstOrDefaultAsync(w => w.UserId == userId && w.EpisodeId == episodeId);

        return entry?.ProgressSeconds ?? 0;
    }

    public async Task<IReadOnlyList<WatchHistory>> GetHistoryAsync(string userId)
    {
        return await _context.WatchHistories
            .Where(w => w.UserId == userId)
            .Include(w => w.Episode)
            .ThenInclude(e => e.AnimeTitle)
            .Include(w => w.Episode)
            .ThenInclude(e => e.Season)
            .OrderByDescending(w => w.WatchedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<WatchHistory>> GetHistoryByTitleAsync(string userId, int animeTitleId)
    {
        return await _context.WatchHistories
            .Where(w => w.UserId == userId && w.Episode.AnimeTitleId == animeTitleId)
            .Include(w => w.Episode)
            .ToListAsync();
    }
}
