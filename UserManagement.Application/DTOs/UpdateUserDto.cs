using System.ComponentModel.DataAnnotations;

namespace UserManagement.Application.DTOs
{
    public class UpdateUserDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Required]
        [MaxLength(11)]
        public string PhoneNumber { get; set; } = null!;

        public int CityId { get; set; }
    }
}
