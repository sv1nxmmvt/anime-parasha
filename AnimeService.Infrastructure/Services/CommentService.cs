using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class CommentService : ICommentService
{
    private readonly AnimeDbContext _context;

    public CommentService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Comment>> GetByTitleIdAsync(int animeTitleId)
    {
        return await _context.Comments
            .Where(c => c.AnimeTitleId == animeTitleId)
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string Error)> CreateAsync(int animeTitleId, string userId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return (false, "Комментарий не может быть пустым.");

        var trimmed = text.Trim();
        if (trimmed.Length > 2000)
            return (false, "Комментарий слишком длинный.");

        var title = await _context.AnimeTitles.FindAsync(animeTitleId);
        if (title == null)
            return (false, "Тайтл не найден.");

        var comment = new Comment
        {
            AnimeTitleId = animeTitleId,
            UserId = userId,
            Text = trimmed
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(int id, string userId, bool isAdmin)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            return (false, "Комментарий не найден.");

        if (comment.UserId != userId && !isAdmin)
            return (false, "Нет прав для удаления этого комментария.");

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }
}
