using ClosedXML.Excel;
using UserManagement.Application.DTOs;
using UserManagement.Application.DTOs.Common;
using UserManagement.Application.DTOs.Reports;
using UserManagement.Application.DTOs.Users;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        #region CRUD

        public async Task<int> CreateAsync(CreateUserDto dto)
        {
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                CityId = dto.CityId,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user.Id;
        }

        public async Task<bool> UpdateAsync(UpdateUserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.Id);

            if (user == null)
                return false;


            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNumber = dto.PhoneNumber;
            user.CityId = dto.CityId;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return false;

            _userRepository.Delete(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        public async Task<int> DeleteRangeAsync(List<int> ids)
        {
            await _userRepository.DeleteRangeAsync(ids);
            return await _userRepository.SaveChangesAsync();
        }

        #endregion

        #region Queries

        public async Task<UserListDto> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdWithCityAsync(id);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return MapToUserListDto(user);
        }

        public async Task<PagedResult<UserListDto>> GetUsersAsync(UserQueryDto query)
        {
            var result = await _userRepository.GetPagedAsync(query);

            return new PagedResult<UserListDto>
            {
                Items = result.Items.Select(MapToUserListDto).ToList(),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
        }

        #endregion

        #region Excel Report

        public async Task<byte[]> GenerateUsersExcelAsync(UserExcelReportDto columns)
        {
            var users = await _userRepository.GetAllForReportAsync();

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Users");

            int row = 1;
            int col = 1;

            if (columns.FirstName) sheet.Cell(row, col++).Value = "First Name";
            if (columns.LastName) sheet.Cell(row, col++).Value = "Last Name";
            if (columns.PhoneNumber) sheet.Cell(row, col++).Value = "Phone Number";
            if (columns.Province) sheet.Cell(row, col++).Value = "Province";
            if (columns.City) sheet.Cell(row, col++).Value = "City";

            foreach (var user in users)
            {
                row++;
                col = 1;

                if (columns.FirstName) sheet.Cell(row, col++).Value = user.FirstName;
                if (columns.LastName) sheet.Cell(row, col++).Value = user.LastName;
                if (columns.PhoneNumber) sheet.Cell(row, col++).Value = user.PhoneNumber;
                if (columns.Province) sheet.Cell(row, col++).Value = user.City.Province.Name;
                if (columns.City) sheet.Cell(row, col++).Value = user.City.Name;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }


        public async Task<List<UserStatisticsDto>> GetUserStatisticsAsync(
    UserStatisticsFilterDto filter)
        {
            return await _userRepository.GetUserStatisticsAsync(
                filter.CityId);
        }



        private static UserListDto MapToUserListDto(User user)
        {
            return new UserListDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                City = user.City.Name,
                Province = user.City.Province.Name
            };
        }

        #endregion
    }
}
