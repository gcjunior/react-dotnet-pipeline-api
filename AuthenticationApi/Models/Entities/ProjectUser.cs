using System.ComponentModel.DataAnnotations;

namespace AuthenticationApi.Models.Entities
{
    public class ProjectUser
    {
        [Key]
        public string UserId { get; set; } = null!;
        public User User { get; set; } = null!;

        [Key]
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public ProjectPermission Permission { get; set; }
    }
}