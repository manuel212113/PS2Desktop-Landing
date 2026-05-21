using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AvatarsController : ControllerBase
{
    private readonly AvatarService _avatarService;

    public AvatarsController(AvatarService avatarService) => _avatarService = avatarService;

    [HttpGet]
    public async Task<ActionResult<List<AvatarDto>>> GetAll()
    {
        var avatars = await _avatarService.GetAvatarsAsync();
        return Ok(avatars.Select(a => new AvatarDto { Id = a.id, Nombre = a.nombre, ImageUrl = a.image_url }).ToList());
    }

    [HttpPost]
    public async Task<ActionResult> Create(CreateAvatarRequest request)
    {
        await _avatarService.CreateAvatarAsync(request.Nombre, request.ImageUrl);
        return Ok(new { message = "Avatar creado" });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _avatarService.DeleteAvatarAsync(id);
        return NoContent();
    }
}
