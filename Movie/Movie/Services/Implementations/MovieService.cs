using Microsoft.EntityFrameworkCore;
using Movie.Data;
using Movie.Data.Entities;
using Movie.Services.Interfaces;

namespace Movie.Services.Implementations;

/// <summary>
/// Сервис для работы с фильмами
/// </summary>
public class MovieService : IMovieService
{
    private readonly CinemaDbContext _context;

    public MovieService(CinemaDbContext context) => _context = context;

    public async Task<IEnumerable<Film>> GetAllAsync() =>
        await _context.Films.Include(f => f.Director).ToListAsync();

    public async Task<Film?> GetByIdAsync(int id) =>
        await _context.Films
            .Include(f => f.Director)
            .Include(f => f.FilmGenres!)
                .ThenInclude(fg => fg!.Genre)
            .Include(f => f.FilmActors!)
                .ThenInclude(fa => fa!.Actor)
            .Include(f => f.Reviews)
            .Include(f => f.TechnicalDetails)
            .FirstOrDefaultAsync(f => f.Id == id);

    public async Task AddAsync(Film film)
    {
        await _context.Films.AddAsync(film);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Film film)
    {
        var existingFilm = await _context.Films.FindAsync(film.Id);
        if (existingFilm == null) throw new Exception("Фильм не найден");

        existingFilm.Title = film.Title;
        existingFilm.Year = film.Year;
        existingFilm.Duration = film.Duration;
        existingFilm.Rating = film.Rating;
        existingFilm.Description = film.Description;
        existingFilm.DirectorId = film.DirectorId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var film = await _context.Films.FindAsync(id);
        if (film == null) throw new Exception("Фильм не найден");

        _context.Films.Remove(film);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Film>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        var allFilms = await _context.Films.Include(f => f.Director).ToListAsync();

        return allFilms
            .Where(f => f.Title != null &&
                        f.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // ✅ ДОБАВЬТЕ ЭТОТ МЕТОД:
    public async Task<Film> AddWithActorsAndGenresAsync(Film film, List<int> actorIds, List<int> genreIds)
    {
        await _context.Films.AddAsync(film);
        await _context.SaveChangesAsync();

        foreach (var actorId in actorIds)
        {
            await _context.FilmActors.AddAsync(new FilmActor
            {
                FilmId = film.Id,
                ActorId = actorId,
                Role = "Актёр"
            });
        }

        foreach (var genreId in genreIds)
        {
            await _context.FilmGenres.AddAsync(new FilmGenre
            {
                FilmId = film.Id,
                GenreId = genreId
            });
        }

        await _context.SaveChangesAsync();
        return film;
    }

    // ✅ ДОБАВЬТЕ ЭТИ МЕТОДЫ:
    public async Task<IEnumerable<Actor>> GetAllActorsAsync() =>
        await _context.Actors.ToListAsync();

    public async Task<IEnumerable<Genre>> GetAllGenresAsync() =>
        await _context.Genres.ToListAsync();
    public async Task UpdateWithActorsAndGenresAsync(Film film, List<int> actorIds, List<int> genreIds)
    {
        // 1. Обновляем основные данные фильма
        var existingFilm = await _context.Films
            .Include(f => f.FilmActors)
            .Include(f => f.FilmGenres)
            .FirstOrDefaultAsync(f => f.Id == film.Id);

        if (existingFilm == null) throw new Exception("Фильм не найден");

        existingFilm.Title = film.Title;
        existingFilm.Year = film.Year;
        existingFilm.Duration = film.Duration;
        existingFilm.Rating = film.Rating;
        existingFilm.Description = film.Description;
        existingFilm.DirectorId = film.DirectorId;

        // 2. Обновляем актёров (удаляем старые, добавляем новые)
        var currentActorIds = existingFilm.FilmActors?.Select(fa => fa.ActorId).ToList() ?? new List<int>();

        // Удаляем
        foreach (var actorId in currentActorIds.Except(actorIds))
        {
            var filmActor = existingFilm.FilmActors?.FirstOrDefault(fa => fa.ActorId == actorId);
            if (filmActor != null)
            {
                _context.FilmActors.Remove(filmActor);
            }
        }

        // Добавляем новых
        foreach (var actorId in actorIds.Except(currentActorIds))
        {
            _context.FilmActors.Add(new FilmActor
            {
                FilmId = film.Id,
                ActorId = actorId,
                Role = "Актёр"
            });
        }

        // 3. Обновляем жанры
        var currentGenreIds = existingFilm.FilmGenres?.Select(fg => fg.GenreId).ToList() ?? new List<int>();

        // Удаляем
        foreach (var genreId in currentGenreIds.Except(genreIds))
        {
            var filmGenre = existingFilm.FilmGenres?.FirstOrDefault(fg => fg.GenreId == genreId);
            if (filmGenre != null)
            {
                _context.FilmGenres.Remove(filmGenre);
            }
        }

        // Добавляем новые
        foreach (var genreId in genreIds.Except(currentGenreIds))
        {
            _context.FilmGenres.Add(new FilmGenre
            {
                FilmId = film.Id,
                GenreId = genreId
            });
        }

        await _context.SaveChangesAsync();
    }
    public async Task UpdateWithActorsAndRolesAsync(Film film, List<int> actorIds, List<string> roles, List<int> genreIds)
    {
        var existingFilm = await _context.Films
            .Include(f => f.FilmActors)
            .Include(f => f.FilmGenres)
            .FirstOrDefaultAsync(f => f.Id == film.Id);

        if (existingFilm == null) throw new Exception("Фильм не найден");

        // Обновляем данные фильма
        existingFilm.Title = film.Title;
        existingFilm.Year = film.Year;
        existingFilm.Duration = film.Duration;
        existingFilm.Rating = film.Rating;
        existingFilm.Description = film.Description;
        existingFilm.DirectorId = film.DirectorId;

        // Обновляем актёров с ролями
        var currentActorIds = existingFilm.FilmActors?.Select(fa => fa.ActorId).ToList() ?? new List<int>();

        // Удаляем старых актёров
        foreach (var actorId in currentActorIds.Except(actorIds))
        {
            var filmActor = existingFilm.FilmActors?.FirstOrDefault(fa => fa.ActorId == actorId);
            if (filmActor != null)
            {
                _context.FilmActors.Remove(filmActor);
            }
        }

        // Добавляем/обновляем актёров с ролями
        for (int i = 0; i < actorIds.Count; i++)
        {
            var actorId = actorIds[i];
            var role = roles[i];

            var filmActor = existingFilm.FilmActors?.FirstOrDefault(fa => fa.ActorId == actorId);
            if (filmActor != null)
            {
                filmActor.Role = role; // Обновляем роль
            }
            else
            {
                _context.FilmActors.Add(new FilmActor
                {
                    FilmId = film.Id,
                    ActorId = actorId,
                    Role = role
                });
            }
        }

        // Обновляем жанры (как раньше)
        var currentGenreIds = existingFilm.FilmGenres?.Select(fg => fg.GenreId).ToList() ?? new List<int>();

        foreach (var genreId in currentGenreIds.Except(genreIds))
        {
            var filmGenre = existingFilm.FilmGenres?.FirstOrDefault(fg => fg.GenreId == genreId);
            if (filmGenre != null)
            {
                _context.FilmGenres.Remove(filmGenre);
            }
        }

        foreach (var genreId in genreIds.Except(currentGenreIds))
        {
            _context.FilmGenres.Add(new FilmGenre
            {
                FilmId = film.Id,
                GenreId = genreId
            });
        }

        await _context.SaveChangesAsync();
    }
}