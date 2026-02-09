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

    [HttpGet("{name}/{sport}")]
    public async Task<IActionResult> GetAthleteDetails(string name, string sport)
    {
        var athlete = await _db.AthleteMedalSummaries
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
}
