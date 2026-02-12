using MedalManagement.Api.Data;
using MedalManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/athlete-details")]
public class AthleteDetailsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AthleteDetailsController(AppDbContext db)
    {
        _db = db;
    }

    // 🔹 Athlete details
    [HttpGet("{name}/{sport}")]
    public async Task<IActionResult> GetAthleteDetails(string name, string sport)
    {
        var athlete = await _db.AthleteMedalSummaries
            .AsNoTracking()
            .FirstOrDefaultAsync(a =>
                a.Name.ToLower() == name.ToLower() &&
                a.Sport.ToLower() == sport.ToLower());

        if (athlete == null)
            return NotFound($"Athlete not found: {name} ({sport})");

        return Ok(new AthleteDetails
        {
            Name = athlete.Name,
            Sport = athlete.Sport,
            Country = athlete.Country,
            Medals = new MedalSummary
            {
                Gold = athlete.Gold,
                Silver = athlete.Silver,
                Bronze = athlete.Bronze
            },
            Highlight = "Olympic medalist with outstanding international performance."
        });
    }

    // 🔹 Athlete medal timeline (FIXED ROUTE)
    [HttpGet("{name}/timeline/{medalType}")]
    public async Task<IActionResult> GetAthleteMedalTimeline(
        string name,
        string medalType)
    {
        medalType = medalType.ToLower();

        var results = await _db.AthleteEvents
            .AsNoTracking()
            .Where(e =>
                e.Name.ToLower() == name.ToLower() &&
                e.Medal != null &&
                e.Medal.ToLower() == medalType)
            .Select(e => new
            {
                e.Year,
                e.Sport,
                e.Event,
                Athlete = e.Name,
                Country = e.Team
            })
            .OrderByDescending(e => e.Year)
            .Take(200)
            .ToListAsync();

        return Ok(results);
    }
}

