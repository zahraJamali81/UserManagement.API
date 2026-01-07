using UserManagement.Application.DTOs;
using UserManagement.Application.DTOs.Common;
using UserManagement.Application.DTOs.Reports;
using UserManagement.Application.DTOs.Users;

namespace UserManagement.Application.Interfaces
{
    public interface IUserService
    {
        Task<int> CreateAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(UpdateUserDto dto);
        Task<bool> DeleteAsync(int id);

        Task<int> DeleteRangeAsync(List<int> ids);

        Task<UserListDto> GetByIdAsync(int id);
        Task<PagedResult<UserListDto>> GetUsersAsync(UserQueryDto query);

        Task<byte[]> GenerateUsersExcelAsync(UserExcelReportDto columns);

        Task<List<UserStatisticsDto>> GetUserStatisticsAsync(UserStatisticsFilterDto filter);


    }
}
