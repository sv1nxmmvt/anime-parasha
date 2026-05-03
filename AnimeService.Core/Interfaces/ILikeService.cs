namespace AnimeService.Core.Interfaces;

public interface ILikeService
{
    Task<bool> IsLikedAsync(int animeTitleId, string userId);
    Task<int> GetCountAsync(int animeTitleId);
    Task<(bool Success, bool IsLiked, string Error)> ToggleLikeAsync(int animeTitleId, string userId);
    Task<IReadOnlyList<AnimeService.Core.Entities.AnimeTitle>> GetLikedTitlesAsync(string userId);
}
