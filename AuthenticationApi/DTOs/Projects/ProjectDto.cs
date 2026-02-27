using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthenticationApi.DTOs.Projects
{
    public class ProjectCreateDto
    {
        [Required]
        public string Name { get; set; } = null!;
        // JSON column
        [Column(TypeName = "nvarchar(max)")]
        public string Coordinates { get; set; } = "{}";
    }

    public class ProjectUpdateDto
    {
        [Required]
        public string Name { get; set; } = null!;
        // JSON column
        [Column(TypeName = "nvarchar(max)")]
        public string Coordinates { get; set; } = "{}";
    }

    public class ProjectReadDto
    {
        public int Id { get; set; } // optional if you want to expose the PK

        [Required]
        public string Name { get; set; } = null!;
        // JSON column
        [Column(TypeName = "nvarchar(max)")]
        public string Coordinates { get; set; } = "{}";
        public List<ProjectUserDto>? Users { get; set; }
    }
}