using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.DTOs;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly GameService _gameService;
    private readonly ThemeService _themeService;
    private readonly UserService _userService;
    private readonly VoteService _voteService;

    public DashboardController(GameService gameService, ThemeService themeService,
        UserService userService, VoteService voteService)
    {
        _gameService = gameService;
        _themeService = themeService;
        _userService = userService;
        _voteService = voteService;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStats>> GetStats()
    {
        var totalGames = await _gameService.GetGameCountAsync();
        var totalThemes = await _themeService.GetThemeCountAsync();
        var totalUsers = await _userService.GetUserCountAsync();
        var (avg, cnt) = await _voteService.GetGlobalAverageRatingAsync();

        return Ok(new DashboardStats
        {
            TotalGames = totalGames,
            TotalThemes = totalThemes,
            TotalUsers = totalUsers,
            TotalVotes = cnt,
            AverageRating = Math.Round(avg, 1)
        });
    }
}
