namespace UserManagement.Application.DTOs.Users
{
    public class UserListDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public string City { get; set; } = null!;
        public string Province { get; set; } = null!;
    }
}
