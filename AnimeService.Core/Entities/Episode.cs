namespace AnimeService.Core.Entities;

public class Episode
{
    public int Id { get; set; }
    public int AnimeTitleId { get; set; }
    public int? SeasonId { get; set; }
    public int? Number { get; set; }
    public string? Name { get; set; }
    public int Duration { get; set; }
    public string VideoPath { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public AnimeTitle AnimeTitle { get; set; } = null!;
    public Season? Season { get; set; }
    public ICollection<WatchHistory> WatchHistories { get; set; } = new List<WatchHistory>();
}
