namespace AnimeService.Core.Entities;

public class Like
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int AnimeTitleId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppUser User { get; set; } = null!;
    public AnimeTitle AnimeTitle { get; set; } = null!;
}
