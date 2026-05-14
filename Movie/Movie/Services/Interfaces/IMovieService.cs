using Movie.Data.Entities;

namespace Movie.Services.Interfaces;

/// <summary>
/// Интерфейс сервиса для работы с фильмами
/// </summary>
public interface IMovieService
{
    Task<IEnumerable<Film>> GetAllAsync();
    Task<Film?> GetByIdAsync(int id);
    Task AddAsync(Film film);
    Task UpdateAsync(Film film);
    Task DeleteAsync(int id);
    Task<IEnumerable<Film>> SearchAsync(string searchTerm);
    Task<IEnumerable<Actor>> GetAllActorsAsync();
    Task<Film> AddWithActorsAndGenresAsync(Film film, List<int> actorIds, List<int> genreIds);
    Task UpdateWithActorsAndGenresAsync(Film film, List<int> actorIds, List<int> genreIds);
    Task UpdateWithActorsAndRolesAsync(Film film, List<int> actorIds, List<string> roles, List<int> genreIds);
    Task<IEnumerable<Genre>> GetAllGenresAsync();
}