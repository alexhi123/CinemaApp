namespace Movie.Data.Entities;

public class FilmActor
{
    public int FilmId { get; set; }
    public Film? Film { get; set; }  // ← Должно быть!

    public int ActorId { get; set; }
    public Actor? Actor { get; set; }  // ← Должно быть!

    public string Role { get; set; } = string.Empty;
}