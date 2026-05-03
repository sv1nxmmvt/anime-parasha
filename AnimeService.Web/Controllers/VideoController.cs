using AnimeService.Core.Interfaces;
using AnimeService.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Web.Controllers;

[ApiController]
[Route("api/video")]
public class VideoController : ControllerBase
{
    private readonly AnimeDbContext _context;
    private readonly IWebHostEnvironment _env;

    public VideoController(AnimeDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet("{episodeId:int}")]
    public IActionResult GetVideo(int episodeId)
    {
        var episode = _context.Episodes.AsNoTracking().FirstOrDefault(e => e.Id == episodeId);
        if (episode == null)
            return NotFound();

        var path = episode.VideoPath;
        if (string.IsNullOrEmpty(path))
            return NotFound();

        if (!Path.IsPathRooted(path))
        {
            path = Path.Combine(_env.ContentRootPath, path);
        }

        if (!System.IO.File.Exists(path))
            return NotFound();

        var mimeType = GetMimeType(path);
        return PhysicalFile(path, mimeType, enableRangeProcessing: true);
    }

    private static string GetMimeType(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            ".ogg" => "video/ogg",
            ".mkv" => "video/x-matroska",
            _ => "application/octet-stream"
        };
    }
}
