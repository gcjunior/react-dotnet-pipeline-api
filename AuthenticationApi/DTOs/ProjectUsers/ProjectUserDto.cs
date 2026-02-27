using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AuthenticationApi.DTOs.Auth;

namespace AuthenticationApi.DTOs.ProjectUsers
{
    public class ProjectUserCreateDto
    {
        [Required]
        public string UserId { get; set; } = null!;
        [Required]
        public int ProjectId { get; set; }
        public int Permission { get; set; }
    }

    public class ProjectUserUpdateDto
    {
        public int Permission { get; set; }
    }

    public class ProjectUserReadDto
    {
        
        public string UserId { get; set; } = null!;
        public int ProjectId { get; set; }
        public ProjectPermission Permission { get; set; }
        public UserDto? User { get; set; }
    }
}