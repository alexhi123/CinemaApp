namespace Movie.Data.Entities;

public class FilmGenre
{
    public int FilmId { get; set; }
    public Film? Film { get; set; }  // ← Должно быть!

    public int GenreId { get; set; }
    public Genre? Genre { get; set; }  // ← Должно быть!
}