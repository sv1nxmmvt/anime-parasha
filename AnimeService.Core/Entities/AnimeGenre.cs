namespace AnimeService.Core.Entities;

public class AnimeGenre
{
    public int AnimeTitleId { get; set; }
    public int GenreId { get; set; }

    public AnimeTitle AnimeTitle { get; set; } = null!;
    public Genre Genre { get; set; } = null!;
}
