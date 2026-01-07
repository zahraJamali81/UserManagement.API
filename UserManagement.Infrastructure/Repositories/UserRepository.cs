using Microsoft.EntityFrameworkCore;
using UserManagement.Application.DTOs.Common;
using UserManagement.Application.DTOs.Reports;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByIdWithCityAsync(int id)
        {
            return await _context.Users
                .Include(u => u.City)
                .ThenInclude(c => c.Province)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }

        public async Task DeleteRangeAsync(List<int> userIds)
        {
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            _context.Users.RemoveRange(users);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<PagedResult<User>> GetPagedAsync(UserQueryDto query)
        {
            var users = _context.Users
                .Include(u => u.City)
                .ThenInclude(c => c.Province)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.FirstName))
                users = users.Where(u => u.FirstName.Contains(query.FirstName));

            if (!string.IsNullOrWhiteSpace(query.LastName))
                users = users.Where(u => u.LastName.Contains(query.LastName));

            if (!string.IsNullOrWhiteSpace(query.PhoneNumber))
                users = users.Where(u => u.PhoneNumber.Contains(query.PhoneNumber));

            if (query.ProvinceId.HasValue)
                users = users.Where(u => u.City.ProvinceId == query.ProvinceId);

            if (query.CityId.HasValue)
                users = users.Where(u => u.CityId == query.CityId);

            var totalCount = await users.CountAsync();

            var items = await users
                .OrderByDescending(u => u.CreatedAt)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }


        public async Task<List<User>> GetAllForReportAsync()
        {
            return await _context.Users
                .Include(u => u.City)
                .ThenInclude(c => c.Province)
                .AsNoTracking()
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();
        }


        public async Task<List<UserStatisticsDto>> GetUserStatisticsAsync(int? cityId)
        {
            var query = _context.Users
                .Include(u => u.City)
                .ThenInclude(c => c.Province)
                .AsNoTracking()
                .AsQueryable();

            if (cityId.HasValue)
            {
                query = query.Where(u => u.CityId == cityId.Value);
            }

            var result = await query
                .GroupBy(u => new
                {
                    Province = u.City.Province.Name,
                    City = u.City.Name
                })
                .Select(g => new UserStatisticsDto
                {
                    Province = g.Key.Province,
                    City = g.Key.City,
                    UserCount = g.Count()
                })
                .OrderByDescending(x => x.UserCount)
                .ToListAsync();

            return result;
        }





    }
}
