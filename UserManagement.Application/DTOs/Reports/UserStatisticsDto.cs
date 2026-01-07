namespace UserManagement.Application.DTOs.Reports
{
    public class UserStatisticsDto
    {
        public string Province { get; set; } = null!;
        public string City { get; set; } = null!;
        public int UserCount { get; set; }
    }

}
