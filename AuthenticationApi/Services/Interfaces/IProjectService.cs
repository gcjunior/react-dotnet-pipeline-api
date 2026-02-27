using AuthenticationApi.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationApi.Services.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetTrackedByIdAsync(int id, bool includeUsers = false);
        Task<Project?> GetByIdAsync(int id, [FromQuery] bool includeUsers = false);
        Task<Project> CreateAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);
        Task<bool> SaveChangesAsync();
    }
}
