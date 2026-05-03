using AnimeService.Core.Enums;

namespace AnimeService.Core.Entities;

public class AnimeTitle
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? TitleOriginal { get; set; }
    public string Description { get; set; } = string.Empty;
    public AnimeTitleType Type { get; set; }
    public string? PosterPath { get; set; }
    public int ReleaseYear { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Genre> Genres { get; set; } = new List<Genre>();
    public ICollection<Season> Seasons { get; set; } = new List<Season>();
    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
