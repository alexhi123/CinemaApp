using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Data.Entities;
namespace Movie.Data.Configurations;

public class FilmTechnicalDetailsConfiguration : IEntityTypeConfiguration<FilmTechnicalDetails>
{
    public void Configure(EntityTypeBuilder<FilmTechnicalDetails> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.OriginalLanguage).HasMaxLength(50);
        builder.Property(t => t.AspectRatio).HasMaxLength(10);
        builder.ToTable("MovieTechnicalDetails");
    }
}