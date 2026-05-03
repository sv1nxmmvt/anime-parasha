using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class LikeService : ILikeService
{
    private readonly AnimeDbContext _context;

    public LikeService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsLikedAsync(int animeTitleId, string userId)
    {
        return await _context.Likes
            .AnyAsync(l => l.AnimeTitleId == animeTitleId && l.UserId == userId);
    }

    public async Task<int> GetCountAsync(int animeTitleId)
    {
        return await _context.Likes
            .CountAsync(l => l.AnimeTitleId == animeTitleId);
    }

    public async Task<(bool Success, bool IsLiked, string Error)> ToggleLikeAsync(int animeTitleId, string userId)
    {
        var existing = await _context.Likes
            .FirstOrDefaultAsync(l => l.AnimeTitleId == animeTitleId && l.UserId == userId);

        if (existing != null)
        {
            _context.Likes.Remove(existing);
            await _context.SaveChangesAsync();
            return (true, false, string.Empty);
        }

        var title = await _context.AnimeTitles.FindAsync(animeTitleId);
        if (title == null)
            return (false, false, "Тайтл не найден.");

        var like = new Like
        {
            AnimeTitleId = animeTitleId,
            UserId = userId
        };

        _context.Likes.Add(like);
        await _context.SaveChangesAsync();
        return (true, true, string.Empty);
    }

    public async Task<IReadOnlyList<AnimeTitle>> GetLikedTitlesAsync(string userId)
    {
        return await _context.Likes
            .Where(l => l.UserId == userId)
            .Include(l => l.AnimeTitle)
            .ThenInclude(t => t.Genres)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => l.AnimeTitle)
            .ToListAsync();
    }
}
