using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class SeasonService : ISeasonService
{
    private readonly AnimeDbContext _context;

    public SeasonService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Season>> GetByTitleIdAsync(int animeTitleId)
    {
        return await _context.Seasons
            .Where(s => s.AnimeTitleId == animeTitleId)
            .OrderBy(s => s.Number)
            .Include(s => s.Episodes)
            .ToListAsync();
    }

    public async Task<Season?> GetByIdAsync(int id)
    {
        return await _context.Seasons
            .Include(s => s.Episodes)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<(bool Success, string Error)> CreateAsync(int animeTitleId, int number, string? name)
    {
        var title = await _context.AnimeTitles.FindAsync(animeTitleId);
        if (title == null)
            return (false, "Тайтл не найден.");

        if (title.Type != Core.Enums.AnimeTitleType.Series)
            return (false, "Сезоны можно добавлять только к сериалам.");

        if (await _context.Seasons.AnyAsync(s => s.AnimeTitleId == animeTitleId && s.Number == number))
            return (false, "Сезон с таким номером уже существует.");

        var season = new Season
        {
            AnimeTitleId = animeTitleId,
            Number = number,
            Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim()
        };

        _context.Seasons.Add(season);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(int id, int number, string? name)
    {
        var season = await _context.Seasons.FindAsync(id);
        if (season == null)
            return (false, "Сезон не найден.");

        if (await _context.Seasons.AnyAsync(s => s.AnimeTitleId == season.AnimeTitleId && s.Id != id && s.Number == number))
            return (false, "Сезон с таким номером уже существует.");

        season.Number = number;
        season.Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(int id)
    {
        var season = await _context.Seasons.FindAsync(id);
        if (season == null)
            return (false, "Сезон не найден.");

        _context.Seasons.Remove(season);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }
}
