using AnimeService.Core.Entities;

namespace AnimeService.Core.Interfaces;

public interface IGenreService
{
    Task<IReadOnlyList<Genre>> GetAllAsync();
    Task<Genre?> GetByIdAsync(int id);
    Task<(bool Success, string Error)> CreateAsync(string name);
    Task<(bool Success, string Error)> RenameAsync(int id, string newName);
    Task<(bool Success, string Error)> DeleteAsync(int id);
}
