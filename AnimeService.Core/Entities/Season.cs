namespace AnimeService.Core.Entities;

public class Season
{
    public int Id { get; set; }
    public int AnimeTitleId { get; set; }
    public int Number { get; set; }
    public string? Name { get; set; }

    public AnimeTitle AnimeTitle { get; set; } = null!;
    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();
}
