using UserManagement.Application.DTOs.Common;
using UserManagement.Application.DTOs.Reports;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByIdWithCityAsync(int id);

        Task AddAsync(User user);
        void Update(User user);
        void Delete(User user);
        Task DeleteRangeAsync(List<int> userIds);

        Task<int> SaveChangesAsync();

        Task<PagedResult<User>> GetPagedAsync(UserQueryDto query);

        Task<List<User>> GetAllForReportAsync();

        Task<List<UserStatisticsDto>> GetUserStatisticsAsync(int? provinceId);
    }
}
