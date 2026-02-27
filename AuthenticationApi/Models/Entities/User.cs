using Microsoft.AspNetCore.Identity;

namespace AuthenticationApi.Models.Entities
{
    public class User : IdentityUser
    {
        public string Role { get; set; } = "User";
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
    }
}