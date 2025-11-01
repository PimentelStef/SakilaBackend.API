using Microsoft.EntityFrameworkCore;
using SakilaBackend.API.Data;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

namespace SakilaBackend.API.Repositories.Implementations
{
    public class FilmRepository : IFilmRepository
    {
        private readonly SakilaDbContext _context;

        public FilmRepository(SakilaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Film>> GetAllAsync() =>
            await _context.Films.Include(f => f.Category).ToListAsync();

        public async Task<Film?> GetByIdAsync(int id) =>
            await _context.Films.Include(f => f.Category)
                                .FirstOrDefaultAsync(f => f.FilmId == id);

        public async Task<Film> CreateAsync(Film film)
        {
            await _context.Films.AddAsync(film);
            await _context.SaveChangesAsync();
            return film;
        }

        public async Task<bool> UpdateAsync(Film film)
        {
            _context.Films.Update(film);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var film = await _context.Films.FindAsync(id);
            if (film == null) return false;

            _context.Films.Remove(film);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
