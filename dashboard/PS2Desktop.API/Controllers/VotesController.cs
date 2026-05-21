using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VotesController : ControllerBase
{
    private readonly VoteService _voteService;

    public VotesController(VoteService voteService) => _voteService = voteService;

    [HttpPost]
    public async Task<ActionResult> Vote(VoteRequest request)
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var success = await _voteService.VoteAsync(request.ItemId, request.ItemType, userId, request.Value);
        if (!success) return BadRequest(new { message = "Error al votar" });
        return Ok(new { message = "Voto registrado" });
    }

    [HttpGet("{itemType}/{itemId}")]
    public async Task<ActionResult> GetRating(string itemType, Guid itemId)
    {
        var (avg, cnt) = await _voteService.GetAverageRatingAsync(itemId, itemType);
        return Ok(new { average = Math.Round(avg, 1), count = cnt });
    }
}
