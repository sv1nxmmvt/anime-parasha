using AnimeService.Core.Entities;
using AnimeService.Core.Enums;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class AnimeTitleService : IAnimeTitleService
{
    private readonly AnimeDbContext _context;

    public AnimeTitleService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AnimeTitle>> GetAllAsync()
    {
        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<AnimeTitle?> GetByIdAsync(int id)
    {
        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<AnimeTitle?> GetByIdWithGenresAndSeasonsAsync(int id)
    {
        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .Include(t => t.Seasons)
            .ThenInclude(s => s.Episodes)
            .Include(t => t.Episodes)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<(bool Success, string Error, int? Id)> CreateAsync(string title, string? titleOriginal, string description, AnimeTitleType type, int releaseYear, List<int> genreIds, string? posterPath)
    {
        if (string.IsNullOrWhiteSpace(title))
            return (false, "Название обязательно.", null);

        var genres = await _context.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync();

        var animeTitle = new AnimeTitle
        {
            Title = title.Trim(),
            TitleOriginal = string.IsNullOrWhiteSpace(titleOriginal) ? null : titleOriginal.Trim(),
            Description = description ?? string.Empty,
            Type = type,
            ReleaseYear = releaseYear,
            PosterPath = posterPath,
            Genres = genres
        };

        _context.AnimeTitles.Add(animeTitle);
        await _context.SaveChangesAsync();
        return (true, string.Empty, animeTitle.Id);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(int id, string title, string? titleOriginal, string description, AnimeTitleType type, int releaseYear, List<int> genreIds, string? posterPath)
    {
        var animeTitle = await _context.AnimeTitles
            .Include(t => t.Genres)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (animeTitle == null)
            return (false, "Тайтл не найден.");

        if (string.IsNullOrWhiteSpace(title))
            return (false, "Название обязательно.");

        var genres = await _context.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync();

        animeTitle.Title = title.Trim();
        animeTitle.TitleOriginal = string.IsNullOrWhiteSpace(titleOriginal) ? null : titleOriginal.Trim();
        animeTitle.Description = description ?? string.Empty;
        animeTitle.Type = type;
        animeTitle.ReleaseYear = releaseYear;
        if (posterPath != null)
            animeTitle.PosterPath = posterPath;

        animeTitle.Genres.Clear();
        foreach (var g in genres)
            animeTitle.Genres.Add(g);

        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(int id)
    {
        var animeTitle = await _context.AnimeTitles.FindAsync(id);
        if (animeTitle == null)
            return (false, "Тайтл не найден.");

        _context.AnimeTitles.Remove(animeTitle);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }
}
