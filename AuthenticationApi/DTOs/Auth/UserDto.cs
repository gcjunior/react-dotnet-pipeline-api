using System.ComponentModel.DataAnnotations;
namespace AuthenticationApi.DTOs.Auth
{
    public class UserDto
    {
        public string Id { get; set; }
        public string? FirstName { get; set; } = null!;
        public string? LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Role { get; set; } = null!;
    }
}