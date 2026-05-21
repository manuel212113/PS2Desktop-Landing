using Microsoft.AspNetCore.Mvc;
using PS2Desktop.API.Models;
using PS2Desktop.API.Services;

namespace PS2Desktop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DownloadsController : ControllerBase
{
    private readonly DownloadService _downloadService;

    public DownloadsController(DownloadService downloadService) => _downloadService = downloadService;

    [HttpGet]
    public async Task<ActionResult<List<DownloadItem>>> GetAll()
    {
        var items = await _downloadService.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("game/{gameId}")]
    public async Task<ActionResult<List<DownloadItem>>> GetByGameId(Guid gameId)
    {
        var items = await _downloadService.GetByGameIdAsync(gameId);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult> Create(DownloadItem item)
    {
        await _downloadService.CreateAsync(item);
        return CreatedAtAction(nameof(GetAll), null, item);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, DownloadItem item)
    {
        item.Id = id;
        await _downloadService.UpdateAsync(item);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _downloadService.DeleteAsync(id);
        return NoContent();
    }
}
