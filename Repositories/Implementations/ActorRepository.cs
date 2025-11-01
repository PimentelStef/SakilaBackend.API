using Microsoft.EntityFrameworkCore;
using SakilaBackend.API.Data;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

namespace SakilaBackend.API.Repositories.Implementations
{
    public class ActorRepository : IActorRepository
    {
        private readonly SakilaDbContext _context;

        public ActorRepository(SakilaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Actor>> GetAllAsync() =>
            await _context.Actors.ToListAsync();

        public async Task<Actor?> GetByIdAsync(int id) =>
            await _context.Actors.FirstOrDefaultAsync(a => a.ActorId == id);

        public async Task<Actor> CreateAsync(Actor actor)
        {
            await _context.Actors.AddAsync(actor);
            await _context.SaveChangesAsync();
            return actor;
        }

        public async Task<bool> UpdateAsync(Actor actor)
        {
            _context.Actors.Update(actor);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var actor = await _context.Actors.FirstOrDefaultAsync(a => a.ActorId == id);
            if (actor == null) return false;

            _context.Actors.Remove(actor);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}