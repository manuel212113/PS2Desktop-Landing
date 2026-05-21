using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;
    private readonly IConfiguration _configuration;

    public AuthController(UserService userService, IConfiguration configuration)
    {
        _userService = userService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await _userService.AuthenticateUserAsync(request.Email, request.Password);
        if (user == null)
            return Unauthorized(new { message = "Credenciales inválidas" });

        return Ok(new AuthResponse
        {
            Token = GenerateJwtToken(user),
            User = MapToDto(user)
        });
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var existing = await _userService.GetUserByEmailAsync(request.Email);
        if (existing != null)
            return BadRequest(new { message = "El email ya está registrado" });

        var user = await _userService.CreateUserAsync(request.Email, request.Password);
        if (user == null)
            return BadRequest(new { message = "Error al crear usuario" });

        return Ok(new AuthResponse
        {
            Token = GenerateJwtToken(user),
            User = MapToDto(user)
        });
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<ActionResult<UserDto>> UpdateProfile(UpdateUserRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var user = await _userService.UpdateUserAsync(userId, request.DisplayName, request.AvatarUrl);
        if (user == null) return NotFound();
        return Ok(MapToDto(user));
    }

    [HttpPost("google-login")]
    public async Task<ActionResult<AuthResponse>> GoogleLogin(GoogleLoginRequest request)
    {
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(request.Credential, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _configuration["Google:ClientId"]! }
            });
        }
        catch
        {
            return Unauthorized(new { message = "Token de Google inválido" });
        }

        var user = await _userService.FindOrCreateUserWithGoogleAsync(
            payload.Subject,
            payload.Email,
            payload.Name,
            payload.Picture);

        if (user == null)
            return BadRequest(new { message = "Error al procesar el inicio de sesión con Google" });

        return Ok(new AuthResponse
        {
            Token = GenerateJwtToken(user),
            User = MapToDto(user)
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var user = await _userService.GetUserByIdAsync(userId);
        if (user == null) return NotFound();
        return Ok(MapToDto(user));
    }

    private string GenerateJwtToken(Models.User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
            new Claim(ClaimTypes.Email, user.email),
            new Claim(ClaimTypes.Role, user.role),
            new Claim(ClaimTypes.Name, user.display_name ?? user.email)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserDto MapToDto(Models.User u) => new()
    {
        Id = u.id,
        Email = u.email,
        AvatarUrl = u.avatar_url,
        DisplayName = u.display_name,
        Role = u.role,
        CreatedAt = u.created_at
    };
}
