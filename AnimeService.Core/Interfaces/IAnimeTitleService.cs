using AnimeService.Core.Entities;
using AnimeService.Core.Enums;

namespace AnimeService.Core.Interfaces;

public interface IAnimeTitleService
{
    Task<IReadOnlyList<AnimeTitle>> GetAllAsync();
    Task<AnimeTitle?> GetByIdAsync(int id);
    Task<AnimeTitle?> GetByIdWithGenresAndSeasonsAsync(int id);
    Task<AnimeTitle?> GetByIdWithDetailsAsync(int id);
    Task<(IReadOnlyList<AnimeTitle> Items, int TotalCount)> GetCatalogAsync(int page, int pageSize, List<int>? genreIds, AnimeTitleType? type);
    Task<IReadOnlyList<AnimeTitle>> GetNewestAsync(int count);
    Task<IReadOnlyList<AnimeTitle>> GetMostLikedAsync(int count);
    Task<IReadOnlyList<AnimeTitle>> GetByGenreAsync(int genreId, int count);
    Task<int> GetLikesCountAsync(int id);
    Task<IReadOnlyList<AnimeTitle>> SearchByNameAsync(string query, int limit);
    Task<(IReadOnlyList<AnimeTitle> Items, int TotalCount)> SearchByNamePagedAsync(string query, int page, int pageSize);
    Task<(bool Success, string Error, int? Id)> CreateAsync(string title, string? titleOriginal, string description, AnimeTitleType type, int releaseYear, List<int> genreIds, string? posterPath);
    Task<(bool Success, string Error)> UpdateAsync(int id, string title, string? titleOriginal, string description, AnimeTitleType type, int releaseYear, List<int> genreIds, string? posterPath);
    Task<(bool Success, string Error)> DeleteAsync(int id);
}
