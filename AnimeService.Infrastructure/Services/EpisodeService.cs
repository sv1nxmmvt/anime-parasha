using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class EpisodeService : IEpisodeService
{
    private readonly AnimeDbContext _context;

    public EpisodeService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Episode>> GetByTitleIdAsync(int animeTitleId)
    {
        return await _context.Episodes
            .Where(e => e.AnimeTitleId == animeTitleId)
            .OrderBy(e => e.SeasonId)
            .ThenBy(e => e.Number)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Episode>> GetBySeasonIdAsync(int seasonId)
    {
        return await _context.Episodes
            .Where(e => e.SeasonId == seasonId)
            .OrderBy(e => e.Number)
            .ToListAsync();
    }

    public async Task<Episode?> GetByIdAsync(int id)
    {
        return await _context.Episodes.FindAsync(id);
    }

    public async Task<Episode?> GetByIdWithRelationsAsync(int id)
    {
        return await _context.Episodes
            .Include(e => e.AnimeTitle)
            .Include(e => e.Season)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Episode?> GetPreviousAsync(int episodeId)
    {
        var current = await _context.Episodes.FindAsync(episodeId);
        if (current == null)
            return null;

        if (current.SeasonId.HasValue)
        {
            return await _context.Episodes
                .Where(e => e.SeasonId == current.SeasonId && e.Number < current.Number)
                .OrderByDescending(e => e.Number)
                .FirstOrDefaultAsync();
        }
        else
        {
            return await _context.Episodes
                .Where(e => e.AnimeTitleId == current.AnimeTitleId && e.Number < current.Number)
                .OrderByDescending(e => e.Number)
                .FirstOrDefaultAsync();
        }
    }

    public async Task<Episode?> GetNextAsync(int episodeId)
    {
        var current = await _context.Episodes.FindAsync(episodeId);
        if (current == null)
            return null;

        if (current.SeasonId.HasValue)
        {
            return await _context.Episodes
                .Where(e => e.SeasonId == current.SeasonId && e.Number > current.Number)
                .OrderBy(e => e.Number)
                .FirstOrDefaultAsync();
        }
        else
        {
            return await _context.Episodes
                .Where(e => e.AnimeTitleId == current.AnimeTitleId && e.Number > current.Number)
                .OrderBy(e => e.Number)
                .FirstOrDefaultAsync();
        }
    }

    public async Task<(bool Success, string Error)> CreateAsync(int animeTitleId, int? seasonId, int? number, string? name, string videoPath, int duration)
    {
        var title = await _context.AnimeTitles.FindAsync(animeTitleId);
        if (title == null)
            return (false, "Тайтл не найден.");

        if (seasonId.HasValue)
        {
            var season = await _context.Seasons.FindAsync(seasonId.Value);
            if (season == null || season.AnimeTitleId != animeTitleId)
                return (false, "Сезон не найден или не принадлежит этому тайтлу.");
        }

        var episode = new Episode
        {
            AnimeTitleId = animeTitleId,
            SeasonId = seasonId,
            Number = number,
            Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim(),
            VideoPath = videoPath,
            Duration = duration
        };

        _context.Episodes.Add(episode);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(int id, int? number, string? name)
    {
        var episode = await _context.Episodes.FindAsync(id);
        if (episode == null)
            return (false, "Эпизод не найден.");

        episode.Number = number;
        episode.Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(int id)
    {
        var episode = await _context.Episodes.FindAsync(id);
        if (episode == null)
            return (false, "Эпизод не найден.");

        _context.Episodes.Remove(episode);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }
}
