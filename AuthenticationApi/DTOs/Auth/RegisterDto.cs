using System.ComponentModel.DataAnnotations;
namespace AuthenticationApi.DTOs.Auth
{
    public class RegisterDto
    {
        public string? FirstName { get; set; } = null!;
        public string? LastName { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        [MaxLength(100, ErrorMessage = "Password must be max 100 characters long.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = null!;
        public string? Role { get; set; } = null!;
    }
}