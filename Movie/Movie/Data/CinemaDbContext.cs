using Microsoft.EntityFrameworkCore;
using Movie.Data.Configurations;
using Movie.Data.Entities;

namespace Movie.Data;

/// <summary>
/// Контекст базы данных киносправочника
/// </summary>
public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options) { }

    public DbSet<Film> Films => Set<Film>();
    public DbSet<Director> Directors => Set<Director>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<FilmGenre> FilmGenres => Set<FilmGenre>();        // ← Переименовал
    public DbSet<FilmActor> FilmActors => Set<FilmActor>();        // ← Переименовал
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<FilmTechnicalDetails> FilmTechnicalDetails => Set<FilmTechnicalDetails>(); // ← Переименовал

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CinemaDbContext).Assembly);
    }
}