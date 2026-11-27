using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly AppDbContext _context;
    public AuditLogsController(AppDbContext context) => _context = context;

    // Seed 50,000+ records
    [HttpPost("seed")]
    public async Task<IActionResult> Seed()
    {
        var logs = Enumerable.Range(1, 50000).Select(i => new AuditLog
        {
            Action = $"Action {i}",
            Timestamp = DateTime.UtcNow.AddSeconds(-i)
        }).ToList();

        await _context.AuditLogs.AddRangeAsync(logs);
        await _context.SaveChangesAsync();
        return Ok("Seeded 50,000+ records.");
    }

    // Optimized read with AsNoTracking and DTO projection
    [HttpGet("report")]
    public async Task<ActionResult<List<AuditLogDto>>> GetReport()
    {
        var result = await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(x => x.Timestamp)
            .Take(1000)
            .Select(x => new AuditLogDto
            {
                Id = x.Id,
                Action = x.Action,
                Timestamp = x.Timestamp
            })
            .ToListAsync();

        return Ok(result);
    }

    // Bulk update
    [HttpPost("archive-old")]
    public async Task<IActionResult> ArchiveOld()
    {
        var cutoff = DateTime.UtcNow.AddDays(-30);
        await _context.AuditLogs
            .Where(x => x.Timestamp < cutoff)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Action, x => "Archived"));
        return Ok("Archived old logs.");
    }

    // Bulk delete
    [HttpDelete("delete-old")]
    public async Task<IActionResult> DeleteOld()
    {
        var cutoff = DateTime.UtcNow.AddYears(-1);
        await _context.AuditLogs
            .Where(x => x.Timestamp < cutoff)
            .ExecuteDeleteAsync();
        return Ok("Deleted old logs.");
    }

    // Query inspection
    [HttpGet("sql")]
    public IActionResult GetSql()
    {
        var query = _context.AuditLogs.Where(x => x.Action == "Archived").AsNoTracking();
        return Ok(query.ToQueryString());
    }
}

public class AuditLogDto
{
    public int Id { get; set; }
    public string Action { get; set; }
    public DateTime Timestamp { get; set; }
}
