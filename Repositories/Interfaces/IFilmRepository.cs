using SakilaBackend.API.Models;

namespace SakilaBackend.API.Repositories.Interfaces
{
    public interface IFilmRepository
    {
        Task<IEnumerable<Film>> GetAllAsync();
        Task<Film?> GetByIdAsync(int id);
        Task<Film> CreateAsync(Film film);
        Task<bool> UpdateAsync(Film film);
        Task<bool> DeleteAsync(int id);
    }
}