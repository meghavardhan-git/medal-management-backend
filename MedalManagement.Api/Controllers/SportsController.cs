using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/sports")]
public class SportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SportsController(AppDbContext db)
    {
        _db = db;
    }

    // 1️⃣ SPORTS PAGE
    [HttpGet]
    public IActionResult GetSports()
    {
        var sports = _db.SportCountryMedalSummaries
            .GroupBy(s => s.Sport)
            .Select(g => new
            {
                sport = g.Key,
                gold = g.Sum(x => x.Gold),
                silver = g.Sum(x => x.Silver),
                bronze = g.Sum(x => x.Bronze)
            })
            .OrderByDescending(x => x.gold)
            .ToList();

        return Ok(sports);
    }

    // 2️⃣ SPORT DETAILS PAGE
    [HttpGet("{sport}")]
    public IActionResult GetSportDetails(string sport)
    {
        var topCountries = _db.SportCountryMedalSummaries
            .Where(s => s.Sport == sport)
            .OrderByDescending(s => s.Gold)
            .Take(10)
            .ToList();

        var topAthletes = _db.SportAthleteMedalSummaries
            .Where(a => a.Sport == sport)
            .OrderByDescending(a => a.Gold)
            .Take(10)
            .ToList();

        return Ok(new
        {
            sport,
            topCountries,
            topAthletes
        });
    }
}
