using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Models;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ThemesController : ControllerBase
{
    private readonly ThemeService _themeService;

    public ThemesController(ThemeService themeService) => _themeService = themeService;

    [HttpGet]
    public async Task<ActionResult<List<ThemeDto>>> GetThemes(
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null)
    {
        var themes = await _themeService.GetThemesAsync(search, sortBy);
        return Ok(themes.Select(MapToDto).ToList());
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<ThemeDto>> CreateTheme(CreateThemeRequest request)
    {
        var theme = new Theme
        {
            nombre = request.Nombre,
            autor = request.Autor,
            descripcion = request.Descripcion,
            caracteristicas = request.Caracteristicas ?? new(),
            video_demo = request.VideoDemo,
            link_descarga = request.LinkDescarga,
            image_url = request.ImageUrl
        };
        await _themeService.CreateThemeAsync(theme);
        return CreatedAtAction(nameof(GetThemes), null, MapToDto(theme));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteTheme(Guid id)
    {
        await _themeService.DeleteThemeAsync(id);
        return NoContent();
    }

    private static ThemeDto MapToDto(Theme t) => new()
    {
        Id = t.id,
        Nombre = t.nombre,
        Autor = t.autor,
        Descripcion = t.descripcion,
        Caracteristicas = t.caracteristicas,
        VideoDemo = t.video_demo,
        LinkDescarga = t.link_descarga,
        ImageUrl = t.image_url,
        CreatedAt = t.created_at
    };
}
