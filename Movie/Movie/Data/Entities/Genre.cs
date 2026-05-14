namespace Movie.Data.Entities;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // ← ДОБАВЬТЕ ЭТО:
    public ICollection<FilmGenre>? FilmGenres { get; set; }
}