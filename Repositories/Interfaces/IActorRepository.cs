using SakilaBackend.API.Models;

namespace SakilaBackend.API.Repositories.Interfaces
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor?> GetByIdAsync(int id);
        Task<Actor> CreateAsync(Actor actor);
        Task<bool> UpdateAsync(Actor actor);
        Task<bool> DeleteAsync(int id);
    }
}
