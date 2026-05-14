namespace Movie.Data.Entities;

public class Film
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Duration { get; set; }
    public decimal Rating { get; set; }
    public string? PosterUrl { get; set; }
    public int DirectorId { get; set; }

    // Навигационные свойства
    public Director? Director { get; set; }           // ← Должно быть!
    public ICollection<FilmGenre>? FilmGenres { get; set; }    // ← Должно быть!
    public ICollection<FilmActor>? FilmActors { get; set; }    // ← Должно быть!
    public ICollection<Review>? Reviews { get; set; }          // ← Должно быть!
    public FilmTechnicalDetails? TechnicalDetails { get; set; } // ← Должно быть!
}