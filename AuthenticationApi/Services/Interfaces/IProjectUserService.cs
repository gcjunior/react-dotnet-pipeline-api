using AuthenticationApi.DTOs.ProjectUsers;
using AuthenticationApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationApi.Services.Interfaces
{
    public interface IProjectUserService
    {
        Task<IEnumerable<ProjectUserReadDto>> GetAllAsync();
        Task<ProjectUser?> GetByUserAndProjectAsync(string userId, int projectId, [FromQuery] bool includeUsers = false);
        Task<ProjectUser> CreateAsync(ProjectUser projectUser);
        Task UpdateAsync(ProjectUser projectUser);
        Task DeleteAsync(ProjectUser projectUser);
        Task<bool> SaveChangesAsync();
    }
}
