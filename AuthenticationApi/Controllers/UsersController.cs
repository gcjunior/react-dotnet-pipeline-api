using System.IdentityModel.Tokens.Jwt;
using System.Net.Sockets;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Constructor for dependency injection
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpGet("{id?}")]
    public async Task<IActionResult> GetUsers([FromRoute] string? id)
    {
        var query = _context.Users.AsNoTracking();
        if (id != null)
            query = query.Where(u => u.Id == id);

        var allUsers = await query.ToListAsync();
        return Ok(allUsers);
    }

    [HttpGet("profilewithtoken")]
    public async Task<IActionResult> GetProfile([FromQuery] string token)
    {
        if (string.IsNullOrEmpty(token))
            return Unauthorized();

        Console.WriteLine("Received token: " + token);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var userIdClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null)
            return Unauthorized();

        Console.WriteLine("userIdClaim: " + userIdClaim);

        var user = await _context.Users.FindAsync(userIdClaim);

        if (user == null)
            return NotFound();

        return Ok(new
        {
            user.Id,
            user.UserName,
            user.Email
        });
    }
}
