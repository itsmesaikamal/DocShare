using DocShare.Api.Data;
using DocShare.Api.DTOs;
using DocShare.Api.Models;
using DocShare.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocShare.Api.Controllers{

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    public AuthController(
        ApplicationDbContext context,
        IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpGet]
    public IActionResult Test()
    {
        return Ok("Auth Working");
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody]RegisterDto dto)
    {
        if(await _context.Users
            .AnyAsync(x =>
                x.Email == dto.Email))
        {
            return BadRequest(
                "Email already exists");
        }

        var user = new User
        {
            Username = dto.Username,

            Email = dto.Email,

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password)
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return Ok("User Registered");
    }

    [HttpPost("login")]
    public async Task<IActionResult>Login([FromBody]LoginDto dto)
    {
        var user =
            await _context.Users
                .FirstOrDefaultAsync(
                    x => x.Email == dto.Email);

        if(user == null)
        {
            return Unauthorized();
        }

        bool valid =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if(!valid)
        {
            return Unauthorized();
        }

        string token =
            _jwtService.GenerateToken(user);

        return Ok(new
        {
            Token = token
        });
    }
}
}