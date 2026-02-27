namespace AuthenticationApi.DTOs.Auth
{
    public class ProjectUserDto
    {
        public string UserId { get; set; } = null!;
        public int ProjectId { get; set; }
        public ProjectPermission Permission { get; set; }
        public UserDto? User { get; set; }
    }
}