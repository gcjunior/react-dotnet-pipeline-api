using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AuthenticationApi.DTOs.Projects;
using AuthenticationApi.Models.Entities;
using AuthenticationApi.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{

    // Constructor for dependency injection
    private readonly IProjectService _service;
    private readonly IMapper _mapper;

    public ProjectsController(IProjectService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    /// <summary>
    /// This C# function uses the Authorize attribute to ensure authorization and returns a list of
    /// projects mapped to a DTO.
    /// </summary>
    /// <returns>
    /// The code snippet is returning an HTTP response with a status code of 200 (OK) along with a
    /// collection of ProjectReadDto objects. The ProjectReadDto objects are mapped from the projects
    /// retrieved by calling the GetAllAsync method from the _service.
    /// </returns>
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectReadDto>>> GetAll()
    {
        var projects = await _service.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ProjectReadDto>>(projects));
    }

    /// <summary>
    /// This C# function retrieves a project by its ID, optionally including users, and returns a mapped
    /// DTO or a NotFound response.
    /// </summary>
    /// <param name="id">The `id` parameter in the `GetById` method is used to specify the unique
    /// identifier of the project that you want to retrieve from the database.</param>
    /// <param name="includeUsers">The `includeUsers` parameter is a boolean parameter that is passed as
    /// a query parameter in the HTTP request. It is used to specify whether to include users associated
    /// with the project when retrieving the project by its ID. By default, its value is set to `false`,
    /// meaning that users will not be</param>
    /// <returns>
    /// The method is returning an `ActionResult<ProjectReadDto?>`. If the `project` is found, it will
    /// return an `Ok` response with the mapped `ProjectReadDto`. If the `project` is not found (i.e.,
    /// `project` is null), it will return a `NotFound` response.
    /// </returns>
    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectReadDto?>> GetById(int id, [FromQuery] bool includeUsers = false)
    {
        var project = await _service.GetByIdAsync(id, includeUsers);
        if (project == null)
            return NotFound();

        return Ok(_mapper.Map<ProjectReadDto?>(project));
    }

    /// <summary>
    /// This C# function creates a new project by mapping a DTO to a project entity, saving it
    /// asynchronously, and returning a read DTO with a CreatedAtAction result.
    /// </summary>
    /// <param name="ProjectCreateDto">The `ProjectCreateDto` is a data transfer object (DTO) used for
    /// creating a new project. It likely contains properties that represent the data needed to create a
    /// project, such as project name, description, start date, end date, etc. In the `Create` method
    /// you provided, the</param>
    /// <returns>
    /// The Create method is returning an ActionResult of type ProjectReadDto.
    /// </returns>
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ProjectReadDto>> Create(ProjectCreateDto dto)
    {
        var project = _mapper.Map<Project>(dto);
        await _service.CreateAsync(project);
        await _service.SaveChangesAsync();

        var readDto = _mapper.Map<ProjectReadDto>(project);

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, readDto);
    }

    /// <summary>
    /// The Update method in a C# controller updates a project entity with the provided data and returns
    /// a NoContent response.
    /// </summary>
    /// <param name="id">The `id` parameter in the `Update` method represents the unique identifier of
    /// the project that you want to update. It is used to retrieve the existing project from the
    /// database based on this identifier.</param>
    /// <param name="ProjectUpdateDto">The `ProjectUpdateDto` is a data transfer object (DTO) that
    /// contains the updated information for a project. It likely includes properties such as project
    /// name, description, start date, end date, etc. The `Update` method in the code snippet is using
    /// this DTO to update an existing project</param>
    /// <returns>
    /// NoContent() is being returned.
    /// </returns>
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProjectUpdateDto dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        _mapper.Map(dto, existing);
        await _service.UpdateAsync(existing);
        await _service.SaveChangesAsync();

        var updatedDto = _mapper.Map<ProjectReadDto>(existing);
        return Ok(updatedDto); // Retorna a entidade atualizada como DTO

    }

    /// <summary>
    /// This C# function uses the HTTP DELETE method to delete an entity by its ID after checking its
    /// existence and then returns a No Content response.
    /// </summary>
    /// <param name="id">The `id` parameter in the `Delete` method represents the unique identifier of
    /// the entity that you want to delete. This identifier is used to locate the specific entity in the
    /// database that you want to remove.</param>
    /// <returns>
    /// NoContent() is being returned.
    /// </returns>
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _service.GetTrackedByIdAsync(id, includeUsers: true);
        if (existing == null)
            return NotFound();

        await _service.DeleteAsync(existing);
        await _service.SaveChangesAsync();

        return NoContent();
    }
}
