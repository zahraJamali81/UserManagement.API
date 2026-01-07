
namespace UserManagement.Application.DTOs.Common
{

    public class UserQueryDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }

        public int? ProvinceId { get; set; }
        public int? CityId { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }


}
