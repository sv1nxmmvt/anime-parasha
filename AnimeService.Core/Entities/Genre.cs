namespace AnimeService.Core.Entities;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<AnimeTitle> AnimeTitles { get; set; } = new List<AnimeTitle>();
}
