namespace Movie.Data.Entities;

public class FilmTechnicalDetails
{
    public int Id { get; set; }
    public string OriginalLanguage { get; set; } = "English";
    public string AspectRatio { get; set; } = "16:9";
    public bool HasSubtitles { get; set; }

    // ← ДОБАВЬТЕ ЭТО:
    public Film? Film { get; set; }
}