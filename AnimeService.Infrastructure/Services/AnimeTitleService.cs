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
            .AsSplitQuery()
            .Include(t => t.Genres)
            .Include(t => t.Seasons)
            .ThenInclude(s => s.Episodes)
            .Include(t => t.Episodes)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<AnimeTitle?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.AnimeTitles
            .AsSplitQuery()
            .Include(t => t.Genres)
            .Include(t => t.Seasons)
            .ThenInclude(s => s.Episodes)
            .Include(t => t.Episodes)
            .Include(t => t.Comments)
            .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<(IReadOnlyList<AnimeTitle> Items, int TotalCount)> GetCatalogAsync(int page, int pageSize, List<int>? genreIds, AnimeTitleType? type)
    {
        var query = _context.AnimeTitles
            .Include(t => t.Genres)
            .AsQueryable();

        if (type.HasValue)
            query = query.Where(t => t.Type == type.Value);

        if (genreIds != null && genreIds.Count > 0)
            query = query.Where(t => t.Genres.Any(g => genreIds.Contains(g.Id)));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<AnimeTitle>> GetNewestAsync(int count)
    {
        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<AnimeTitle>> GetMostLikedAsync(int count)
    {
        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .OrderByDescending(t => t.Likes.Count)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<AnimeTitle>> GetByGenreAsync(int genreId, int count)
    {
        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .Where(t => t.Genres.Any(g => g.Id == genreId))
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> GetLikesCountAsync(int id)
    {
        return await _context.Likes.CountAsync(l => l.AnimeTitleId == id);
    }

    public async Task<IReadOnlyList<AnimeTitle>> SearchByNameAsync(string query, int limit)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return new List<AnimeTitle>();

        var pattern = $"%{query.Trim()}%";

        return await _context.AnimeTitles
            .Include(t => t.Genres)
            .Where(t => EF.Functions.ILike(t.Title, pattern) || EF.Functions.ILike(t.TitleOriginal ?? "", pattern))
            .OrderBy(t => t.Title)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<(IReadOnlyList<AnimeTitle> Items, int TotalCount)> SearchByNamePagedAsync(string query, int page, int pageSize)
    {
        if (string.IsNullOrWhiteSpace(query))
            return (new List<AnimeTitle>(), 0);

        var pattern = $"%{query.Trim()}%";

        var q = _context.AnimeTitles
            .Include(t => t.Genres)
            .Where(t => EF.Functions.ILike(t.Title, pattern) || EF.Functions.ILike(t.TitleOriginal ?? "", pattern));

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderBy(t => t.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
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
