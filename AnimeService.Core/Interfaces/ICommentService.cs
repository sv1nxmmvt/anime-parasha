using AnimeService.Core.Entities;

namespace AnimeService.Core.Interfaces;

public interface ICommentService
{
    Task<IReadOnlyList<Comment>> GetByTitleIdAsync(int animeTitleId);
    Task<(bool Success, string Error)> CreateAsync(int animeTitleId, string userId, string text);
    Task<(bool Success, string Error)> DeleteAsync(int id, string userId, bool isAdmin);
}
