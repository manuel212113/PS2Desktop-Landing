using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Models;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly GameService _gameService;

    public GamesController(GameService gameService) => _gameService = gameService;

    [HttpGet]
    public async Task<ActionResult<GameListResponse>> GetGames(
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? genre = null)
    {
        var games = await _gameService.GetGamesAsync(limit, offset, search, sortBy, genre);
        var total = await _gameService.GetGameCountAsync(search, genre);
        return Ok(new GameListResponse
        {
            Games = games.Select(MapToDto).ToList(),
            Total = total
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GameDto>> GetGame(Guid id)
    {
        var game = await _gameService.GetGameByIdAsync(id);
        if (game == null) return NotFound();
        return Ok(MapToDto(game));
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<GameDto>> CreateGame(CreateGameRequest request)
    {
        var game = new Game
        {
            id = Guid.NewGuid(),
            game_id = request.GameId,
            nombre = request.Nombre,
            autor = request.Autor,
            publisher = request.Publisher,
            descripcion = request.Descripcion,
            genero = request.Genero,
            fecha_lanzamiento = request.FechaLanzamiento,
            region = request.Region,
            media_type = request.MediaType,
            jugadores = request.Jugadores,
            resolucion = request.Resolucion,
            widescreen = request.Widescreen,
            caracteristicas = request.Caracteristicas,
            video_demo = request.VideoDemo,
            link_descarga = request.LinkDescarga,
            image_url = request.ImageUrl,
            created_at = DateTime.UtcNow
        };
        await _gameService.CreateGameAsync(game);
        return CreatedAtAction(nameof(GetGame), new { id = game.id }, MapToDto(game));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<GameDto>> UpdateGame(Guid id, CreateGameRequest request)
    {
        var existing = await _gameService.GetGameByIdAsync(id);
        if (existing == null) return NotFound();

        var game = new Game
        {
            game_id = request.GameId,
            nombre = request.Nombre,
            autor = request.Autor,
            publisher = request.Publisher,
            descripcion = request.Descripcion,
            genero = request.Genero,
            fecha_lanzamiento = request.FechaLanzamiento,
            region = request.Region,
            media_type = request.MediaType,
            jugadores = request.Jugadores,
            resolucion = request.Resolucion,
            widescreen = request.Widescreen,
            caracteristicas = request.Caracteristicas,
            video_demo = request.VideoDemo,
            link_descarga = request.LinkDescarga,
            image_url = request.ImageUrl,
        };
        await _gameService.UpdateGameAsync(id, game);
        var updated = await _gameService.GetGameByIdAsync(id);
        return Ok(MapToDto(updated!));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteGame(Guid id)
    {
        await _gameService.DeleteGameAsync(id);
        return NoContent();
    }

    private static GameDto MapToDto(Game g) => new()
    {
        Id = g.id,
        GameId = g.game_id,
        Nombre = g.nombre,
        Autor = g.autor,
        Publisher = g.publisher,
        Descripcion = g.descripcion,
        Genero = g.genero,
        FechaLanzamiento = g.fecha_lanzamiento,
        Region = g.region,
        MediaType = g.media_type,
        Jugadores = g.jugadores,
        Resolucion = g.resolucion,
        Widescreen = g.widescreen,
        Caracteristicas = g.caracteristicas,
        VideoDemo = g.video_demo,
        LinkDescarga = g.link_descarga,
        ImageUrl = g.image_url,
        CreatedAt = g.created_at,
        AverageRating = g.average_rating,
        VotesCount = g.votes_count
    };
}
