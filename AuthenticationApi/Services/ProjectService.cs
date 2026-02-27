using Microsoft.EntityFrameworkCore;
using AuthenticationApi.Models.Entities;
using AuthenticationApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AuthenticationApi.DTOs.Projects;

namespace AuthenticationApi.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects.ToListAsync();
        }

        public async Task<Project?> GetTrackedByIdAsync(int id, bool includeUsers = false)
        {
            var query = _context.Projects.AsQueryable();
            if (includeUsers)
                query = query.Include(p => p.ProjectUsers)
                             .ThenInclude(pu => pu.User);

            return await query.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Project?> GetByIdAsync(int id, bool includeUsers = false)
        {
            var query = _context.Projects.AsQueryable();

            if (includeUsers)
            {
                query = query.Include(p => p.ProjectUsers)
                             .ThenInclude(pu => pu.User);
            }

            var project = await query.FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
                return null;

            var projectDto = new Project
            {
                Id = project.Id,
                Name = project.Name,
                Coordinates = project.Coordinates,
                ProjectUsers = includeUsers
                    ? project.ProjectUsers.Select(pu => new ProjectUser
                    {
                        UserId = pu.UserId,
                        ProjectId = pu.ProjectId,
                        Permission = pu.Permission,
                        User = new User
                        {
                            Id = pu.User.Id,
                            Email = pu.User.Email,
                            FirstName = pu.User.FirstName
                        }
                    }).ToList()
                    : new List<ProjectUser>()
            };

            return projectDto;
        }

        public async Task<Project> CreateAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            return project;
        }

        public async Task UpdateAsync(Project project)
        {
            await Task.CompletedTask;
            // _context.Projects.Update(project);
            // await Task.CompletedTask;
        }

        public async Task DeleteAsync(Project project)
        {
            _context.Projects.Remove(project);
            await Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}