using AnimeService.Core.Entities;

namespace AnimeService.Core.Interfaces;

public interface IEpisodeService
{
    Task<IReadOnlyList<Episode>> GetByTitleIdAsync(int animeTitleId);
    Task<IReadOnlyList<Episode>> GetBySeasonIdAsync(int seasonId);
    Task<Episode?> GetByIdAsync(int id);
    Task<(bool Success, string Error)> CreateAsync(int animeTitleId, int? seasonId, int? number, string? name, string videoPath, int duration);
    Task<(bool Success, string Error)> UpdateAsync(int id, int? number, string? name);
    Task<(bool Success, string Error)> DeleteAsync(int id);
}
