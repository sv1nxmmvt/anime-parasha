using AnimeService.Core.Entities;
using AnimeService.Core.Enums;

namespace AnimeService.Core.Interfaces;

public interface IAnimeTitleService
{
    Task<IReadOnlyList<AnimeTitle>> GetAllAsync();
    Task<AnimeTitle?> GetByIdAsync(int id);
    Task<AnimeTitle?> GetByIdWithGenresAndSeasonsAsync(int id);
    Task<(bool Success, string Error, int? Id)> CreateAsync(string title, string? titleOriginal, string description, AnimeTitleType type, int releaseYear, List<int> genreIds, string? posterPath);
    Task<(bool Success, string Error)> UpdateAsync(int id, string title, string? titleOriginal, string description, AnimeTitleType type, int releaseYear, List<int> genreIds, string? posterPath);
    Task<(bool Success, string Error)> DeleteAsync(int id);
}
