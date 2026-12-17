using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        public string Role { get; set; } = "Admin";
    }
}