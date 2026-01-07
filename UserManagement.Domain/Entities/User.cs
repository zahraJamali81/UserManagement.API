namespace UserManagement.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public int CityId { get; set; }
        public City City { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
