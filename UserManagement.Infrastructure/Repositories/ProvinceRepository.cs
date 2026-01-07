
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Repositories
{
    public class ProvinceRepository : IProvinceRepository
    {
        private readonly ApplicationDbContext _context;

        public ProvinceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Province>> GetAllAsync()
        {
            return await _context.Provinces
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<List<City>> GetCitiesByProvinceIdAsync(int provinceId)
        {
            return await _context.Cities
                .AsNoTracking()
                .Where(c => c.ProvinceId == provinceId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }

}
