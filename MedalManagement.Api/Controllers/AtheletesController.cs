using MedalManagement.Api.Data;
using MedalManagement.Api.Models;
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
        var athletes = await _db.Athletes.ToListAsync();
        return Ok(athletes);
    }

    // GET: api/athletes/{name}
    [HttpGet("{name}")]
    public async Task<IActionResult> GetAthlete(string name)
    {
        var athlete = await _db.Athletes
            .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());


        if (athlete == null)
            return NotFound();

        return Ok(athlete);
    }
    [HttpGet("top/gold")]
    public IActionResult GetTopGoldAthletes()
    {
        return Ok(
            _db.Athletes
                .OrderByDescending(a => a.Gold)
                .Take(5)
                .ToList()
        );
    }
    [HttpGet("top/silver")]
    public IActionResult GetTopSilverAthletes()
    {
        return Ok(
            _db.Athletes
                .OrderByDescending(a => a.Silver)
                .Take(5)
                .ToList()
        );
    }

    [HttpGet("top/bronze")]
    public IActionResult GetTopBronzeAthletes()
    {
        return Ok(
           _db.Athletes
                .OrderByDescending(a => a.Bronze)
                .Take(5)
                .ToList()
        );
    }

}