using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AuthenticationApi.DTOs.Auth;
using AuthenticationApi.DTOs.ProjectUsers;
using AuthenticationApi.Models.Entities;
using AuthenticationApi.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/projectUsers")]
public class ProjectUsersController : ControllerBase
{

    // Constructor for dependency injection
    private readonly AppDbContext _context;
    private readonly IProjectUserService _service;
    private readonly IMapper _mapper;

    public ProjectUsersController(AppDbContext context, IProjectUserService service, IMapper mapper)
    {
        _context = context;
        _service = service;
        _mapper = mapper;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectUserReadDto>>> GetAll()
    {
        var projects = await _service.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ProjectUserReadDto>>(projects));
    }

    [Authorize]
    [HttpGet("{userId}/{projectId}")]
    public async Task<ActionResult<ProjectUserReadDto>> GetByUserAndProjectAsync(string userId, int projectId)
    {
        var projectUser = await _service.GetByUserAndProjectAsync(userId, projectId);
        if (projectUser == null)
            return NotFound();

        return Ok(_mapper.Map<ProjectUserReadDto?>(projectUser));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ProjectUserReadDto>> Create(ProjectUserCreateDto dto)
    {
        var projectUser = _mapper.Map<ProjectUser>(dto);
        await _service.CreateAsync(projectUser);
        await _service.SaveChangesAsync();

        var readDto = _mapper.Map<ProjectUserReadDto>(projectUser);

        return CreatedAtAction(nameof(GetByUserAndProjectAsync), new { userId = projectUser.UserId, projectId = projectUser.ProjectId }, readDto);
    }

    [Authorize]
    [HttpPut("{userId}/{projectId}")]
    public async Task<IActionResult> Update(string userId, int projectId, ProjectUserUpdateDto dto)
    {
        var existing = await _service.GetByUserAndProjectAsync(userId, projectId);
        if (existing == null)
            return NotFound();

        // if (Enum.IsDefined(typeof(ProjectPermission), dto.Permission))
        // {
        //     existing.Permission = (ProjectPermission)dto.Permission;
        // }

        _mapper.Map(dto, existing);
        await _service.UpdateAsync(existing);
        await _service.SaveChangesAsync();

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{userId}/{projectId}")]
    public async Task<IActionResult> Delete(string userId, int projectId)
    {
        var existing = await _service.GetByUserAndProjectAsync(userId, projectId);
        if (existing == null)
            return NotFound();

        await _service.DeleteAsync(existing);
        await _service.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Creates a new project user.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/projectUsers
    ///     {
    ///        "userId": "USER_ID_HASH",
    ///        "projectId": 1,
    ///        "permission": "Read"
    ///     }
    ///
    /// </remarks>
    // [Authorize]
    // [HttpPost]
    // public async Task<ActionResult> CreateProjectUser([FromBody] ProjectUserDto projUserDto)
    // {
    //     var projectUser = new ProjectUser
    //     {
    //         UserId = projUserDto.UserId,
    //         ProjectId = projUserDto.ProjectId,
    //         Permission = projUserDto.Permission
    //     };

    //     _context.ProjectUsers.Add(projectUser);
    //     await _context.SaveChangesAsync();

    //     return CreatedAtAction(
    //         nameof(CreateProjectUser),
    //         projectUser
    //     );
    // }
}
