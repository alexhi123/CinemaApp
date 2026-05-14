using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Data.Entities;
namespace Movie.Data.Configurations;

public class FilmGenreConfiguration : IEntityTypeConfiguration<FilmGenre>
{
    public void Configure(EntityTypeBuilder<FilmGenre> builder)
    {
        builder.HasKey(mg => new { mg.FilmId, mg.GenreId });
        builder.HasIndex(mg => new { mg.FilmId, mg.GenreId }).IsUnique();
        builder.ToTable("FilmGenres");
    }
}