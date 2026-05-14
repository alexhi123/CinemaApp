using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Data.Entities;
using static System.Net.WebRequestMethods;

namespace Movie.Data.Configurations;

public class FilmConfiguration : IEntityTypeConfiguration<Film>
{
    public void Configure(EntityTypeBuilder<Film> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Title).IsRequired().HasMaxLength(200);
        builder.Property(f => f.Description).HasMaxLength(2000);
        builder.Property(f => f.Year).IsRequired();
        builder.Property(f => f.Duration).IsRequired();
        builder.Property(f => f.Rating).HasPrecision(3, 1).HasDefaultValue(0);

        builder.HasOne(f => f.Director)
            .WithMany(d => d.Films)
            .HasForeignKey(f => f.DirectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(f => f.FilmGenres).WithOne(fg => fg.Film).HasForeignKey(fg => fg.FilmId);
        builder.HasMany(f => f.FilmActors).WithOne(fa => fa.Film).HasForeignKey(fa => fa.FilmId);
        builder.HasMany(f => f.Reviews).WithOne(r => r.Film).HasForeignKey(r => r.FilmId);

        builder.HasOne(f => f.TechnicalDetails)
            .WithOne(t => t.Film)
            .HasForeignKey<FilmTechnicalDetails>(t => t.Id);

        builder.ToTable("Films");
    }
}