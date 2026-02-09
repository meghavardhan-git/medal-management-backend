using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/athletes")]
public class AthletesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AthletesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/athletes
    [HttpGet]
    public async Task<IActionResult> GetAthletes()
    {
        var athletes = await _db.AthleteMedalSummaries
            .AsNoTracking()
            .OrderByDescending(a => a.Gold)
            .ToListAsync();

        return Ok(athletes);
    }

    [HttpGet("top/gold")]
    public async Task<IActionResult> GetTopGoldAthletes()
    {
        return Ok(
            await _db.AthleteMedalSummaries
                .AsNoTracking()
                .OrderByDescending(a => a.Gold)
                .Take(5)
                .ToListAsync()
        );
    }

    [HttpGet("top/silver")]
    public async Task<IActionResult> GetTopSilverAthletes()
    {
        return Ok(
            await _db.AthleteMedalSummaries
                .AsNoTracking()
                .OrderByDescending(a => a.Silver)
                .Take(5)
                .ToListAsync()
        );
    }

    [HttpGet("top/bronze")]
    public async Task<IActionResult> GetTopBronzeAthletes()
    {
        return Ok(
            await _db.AthleteMedalSummaries
                .AsNoTracking()
                .OrderByDescending(a => a.Bronze)
                .Take(5)
                .ToListAsync()
        );
    }
}
