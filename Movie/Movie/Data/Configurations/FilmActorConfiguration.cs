using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Data.Entities;
namespace Movie.Data.Configurations;

public class FilmActorConfiguration : IEntityTypeConfiguration<FilmActor>
{
    public void Configure(EntityTypeBuilder<FilmActor> builder)
    {
        builder.HasKey(ma => new { ma.FilmId, ma.ActorId });
        builder.Property(ma => ma.Role).IsRequired().HasMaxLength(100);
        builder.HasIndex(ma => new { ma.FilmId, ma.ActorId }).IsUnique();
        builder.ToTable("FilmActors");
    }
}