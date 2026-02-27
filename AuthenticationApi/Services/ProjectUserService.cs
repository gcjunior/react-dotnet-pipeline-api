using Microsoft.EntityFrameworkCore;
using AuthenticationApi.Models.Entities;
using AuthenticationApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AuthenticationApi.DTOs.ProjectUsers;
using AuthenticationApi.DTOs.Auth;

namespace AuthenticationApi.Services
{
    public class ProjectUserService : IProjectUserService
    {
        private readonly AppDbContext _context;

        public ProjectUserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectUserReadDto>> GetAllAsync()
        {
            return await _context.ProjectUsers.Select(pu => new ProjectUserReadDto
            {
                UserId = pu.UserId,
                ProjectId = pu.ProjectId,
                Permission = pu.Permission,
                User = new UserDto
                {
                    Id = pu.User.Id,
                    Email = pu.User.Email,
                    FirstName = pu.User.FirstName
                }
            }).ToListAsync();
        }

        public async Task<ProjectUser?> GetByUserAndProjectAsync(string userId, int projectId, [FromQuery] bool includeUsers = false)
        {
            var query = _context.ProjectUsers.AsQueryable();

            if (includeUsers)
            {
                query = query.Include(pu => pu.User);
            }

            var projectUser = await query.FirstOrDefaultAsync(pu => pu.UserId == userId && pu.ProjectId == projectId);

            if (projectUser == null)
                return null;

            return projectUser;
        }

        public async Task<ProjectUser> CreateAsync(ProjectUser projectUser)
        {
            try
            {
                if (_context.ProjectUsers.Any(x => x.UserId == projectUser.UserId && x.ProjectId == projectUser.ProjectId))
                    throw new DomainException("User already assigned to project");
                if (!_context.Projects.Any(x => x.Id == projectUser.ProjectId))
                    throw new DomainException("Project does not exist");
                if (!_context.Users.Any(x => x.Id == projectUser.UserId))
                    throw new DomainException("User does not exist");
                await _context.ProjectUsers.AddAsync(projectUser);
                return projectUser;
            }
            catch (Exception ex)
            {
                throw new DomainException($"Error creating ProjectUser: {ex.Message}");
            }
        }

        public async Task UpdateAsync(ProjectUser projectUser)
        {
            _context.ProjectUsers.Update(projectUser);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(ProjectUser projectUser)
        {
            _context.ProjectUsers.Remove(projectUser);
            await Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}