using AnimeService.Core.Entities;

namespace AnimeService.Core.Interfaces;

public interface ISeasonService
{
    Task<IReadOnlyList<Season>> GetByTitleIdAsync(int animeTitleId);
    Task<Season?> GetByIdAsync(int id);
    Task<(bool Success, string Error)> CreateAsync(int animeTitleId, int number, string? name);
    Task<(bool Success, string Error)> UpdateAsync(int id, int number, string? name);
    Task<(bool Success, string Error)> DeleteAsync(int id);
}
