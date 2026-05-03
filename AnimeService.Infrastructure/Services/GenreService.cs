using AnimeService.Core.Entities;
using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Services;

public class GenreService : IGenreService
{
    private readonly AnimeDbContext _context;

    public GenreService(AnimeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Genre>> GetAllAsync()
    {
        return await _context.Genres.OrderBy(g => g.Name).ToListAsync();
    }

    public async Task<Genre?> GetByIdAsync(int id)
    {
        return await _context.Genres.FindAsync(id);
    }

    public async Task<(bool Success, string Error)> CreateAsync(string name)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
            return (false, "Название жанра не может быть пустым.");

        if (await _context.Genres.AnyAsync(g => g.Name.ToLower() == trimmed.ToLower()))
            return (false, "Жанр с таким названием уже существует.");

        _context.Genres.Add(new Genre { Name = trimmed });
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> RenameAsync(int id, string newName)
    {
        var trimmed = newName.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
            return (false, "Название жанра не может быть пустым.");

        var genre = await _context.Genres.FindAsync(id);
        if (genre == null)
            return (false, "Жанр не найден.");

        if (await _context.Genres.AnyAsync(g => g.Id != id && g.Name.ToLower() == trimmed.ToLower()))
            return (false, "Жанр с таким названием уже существует.");

        genre.Name = trimmed;
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(int id)
    {
        var genre = await _context.Genres.FindAsync(id);
        if (genre == null)
            return (false, "Жанр не найден.");

        _context.Genres.Remove(genre);
        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }
}
