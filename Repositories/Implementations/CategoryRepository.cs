using Microsoft.EntityFrameworkCore;
using SakilaBackend.API.Data;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

namespace SakilaBackend.API.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly SakilaDbContext _context;

        public CategoryRepository(SakilaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() =>
            await _context.Categories.ToListAsync();

        public async Task<Category?> GetByIdAsync(int id) =>
            await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);

        public async Task<Category> CreateAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            _context.Categories.Remove(category);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}