using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AuthenticationApi.DTOs.Projects;

namespace AuthenticationApi.Models.Entities
{
    public class Project
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        // JSON column
        [Column(TypeName = "nvarchar(max)")]
        public string Coordinates { get; set; } = "{}";
        // Navigation property to link ProjectUsers
        public ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
        // Optional DTO-like property for convenience
        // public List<ProjectUserDto> Users { get; set; } = new List<ProjectUserDto>();
    }
}