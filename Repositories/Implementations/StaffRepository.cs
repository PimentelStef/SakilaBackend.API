using Microsoft.EntityFrameworkCore;
using SakilaBackend.API.Data;
using SakilaBackend.API.Models;
using SakilaBackend.API.Repositories.Interfaces;

namespace SakilaBackend.API.Repositories.Implementations
{
    public class StaffRepository : IStaffRepository
    {
        private readonly SakilaDbContext _context;

        public StaffRepository(SakilaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Staff>> GetAllAsync()
        {
            return await _context.Staffs.ToListAsync();
        }

        public async Task<Staff?> GetByIdAsync(int id)
        {
            return await _context.Staffs.FirstOrDefaultAsync(s => s.StaffId == id);
        }

        public async Task<Staff> CreateAsync(Staff staff)
        {
            await _context.Staffs.AddAsync(staff);
            await _context.SaveChangesAsync();
            return staff;
        }

        public async Task<bool> UpdateAsync(Staff staff)
        {
            _context.Staffs.Update(staff);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.StaffId == id);
            if (staff == null)
                return false;

            _context.Staffs.Remove(staff);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}