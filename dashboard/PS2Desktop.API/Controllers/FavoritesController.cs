using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly FavoriteService _favoriteService;

    public FavoritesController(FavoriteService favoriteService) => _favoriteService = favoriteService;

    [HttpPost("toggle")]
    public async Task<ActionResult> ToggleFavorite(FavoriteRequest request)
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        await _favoriteService.ToggleFavoriteAsync(userId, request.ItemId, request.ItemType);
        return Ok(new { message = "Favorito actualizado" });
    }

    [HttpGet]
    public async Task<ActionResult> GetMyFavorites()
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
        return Ok(favorites.Select(f => new { itemId = f.ItemId, itemType = f.ItemType }).ToList());
    }

    [HttpGet("check/{itemType}/{itemId}")]
    public async Task<ActionResult> CheckFavorite(string itemType, Guid itemId)
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var isFav = await _favoriteService.IsFavoriteAsync(userId, itemId, itemType);
        return Ok(new { isFavorite = isFav });
    }
}
