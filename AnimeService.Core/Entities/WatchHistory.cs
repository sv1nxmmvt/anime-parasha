namespace AnimeService.Core.Entities;

public class WatchHistory
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int EpisodeId { get; set; }
    public DateTime WatchedAt { get; set; } = DateTime.UtcNow;
    public int ProgressSeconds { get; set; }

    public AppUser User { get; set; } = null!;
    public Episode Episode { get; set; } = null!;
}
