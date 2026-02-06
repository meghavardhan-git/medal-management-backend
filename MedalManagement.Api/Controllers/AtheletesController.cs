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
            .FirstOrDefaultAsync(a => a.Name == name);

        if (athlete == null)
            return NotFound();

        return Ok(athlete);
    }
}