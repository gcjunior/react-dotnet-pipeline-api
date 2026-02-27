namespace AuthenticationApi.DTOs.Projects
{
    public class ProjectResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ProjectUserDto> Users { get; set; }
    }
}