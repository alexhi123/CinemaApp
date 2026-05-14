namespace Movie.Data.Entities;

public class Director
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Biography { get; set; }

    // ← ДОБАВЬТЕ ЭТО:
    public ICollection<Film>? Films { get; set; }
}