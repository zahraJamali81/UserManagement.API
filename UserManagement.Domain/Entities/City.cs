namespace UserManagement.Domain.Entities
{
    public class City
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;

        public int ProvinceId { get; set; }
        public Province Province { get; set; } = null!;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
