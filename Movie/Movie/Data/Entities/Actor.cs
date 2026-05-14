namespace Movie.Data.Entities;

public class Actor
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? PhotoUrl { get; set; }

    // ← ДОБАВЬТЕ ЭТО:
    public ICollection<FilmActor>? FilmActors { get; set; }
}