using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService) => _userService = userService;

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users.Select(u => new UserDto
        {
            Id = u.id,
            Email = u.email,
            AvatarUrl = u.avatar_url,
            DisplayName = u.display_name,
            Role = u.role,
            CreatedAt = u.created_at
        }).ToList());
    }

    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateRole(Guid id, UpdateRoleRequest request)
    {
        await _userService.UpdateUserRoleAsync(id, request.Role);
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(Guid id, UpdateUserRequest request)
    {
        var user = await _userService.UpdateUserAsync(id, request.DisplayName, request.AvatarUrl);
        if (user == null) return NotFound();
        return Ok(new UserDto
        {
            Id = user.id,
            Email = user.email,
            AvatarUrl = user.avatar_url,
            DisplayName = user.display_name,
            Role = user.role,
            CreatedAt = user.created_at
        });
    }
}
