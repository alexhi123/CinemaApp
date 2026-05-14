namespace Movie.Data.Entities;

public class Review
{
    public int Id { get; set; }
    public int FilmId { get; set; }  // ← Обратите внимание: FilmId, не MovieId!

    // ← ДОБАВЬТЕ ЭТО:
    public Film? Film { get; set; }

    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}