using MedalManagement.Api.Data;
using MedalManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/countries")]
public class CountriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CountriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetCountries()
    {
        var countries = await _db.CountryMedalSummaries
            .AsNoTracking()
            .OrderByDescending(c => c.Gold)
            .ToListAsync();

        return Ok(countries);
    }

    [HttpGet("{noc}/summary")]
    public async Task<IActionResult> GetCountryAiSummary(
    string noc,
    [FromServices] GeminiService gemini)
    {
        var country = await _db.CountryMedalSummaries
            .AsNoTracking()
            .Where(c => c.NOC == noc)
            .OrderByDescending(c => c.Gold)
            .FirstOrDefaultAsync();

        if (country == null)
            return NotFound();

        var prompt = $@"
You are an Olympic sports historian.

Write a concise but informative Olympic summary for {country.Country}.

Use the medal counts below as factual data:
Gold medals: {country.Gold}
Silver medals: {country.Silver}
Bronze medals: {country.Bronze}

In your response:
- Explain what these numbers represent historically
- Mention the country's traditional strengths in sports
- Mention 2–3 famous Olympic athletes (no exact stats required)
- Highlight why this country is important in Olympic history

Do NOT fabricate medal numbers.
Do NOT claim specific years or records unless widely known.
Keep the tone factual and engaging.
Limit to 120–150 words.
";


        var summary = await gemini.GetCountrySummary(prompt);

        return Ok(new
        {
            country.Country,
            country.NOC,
            country.Gold,
            country.Silver,
            country.Bronze,
            summary
        });
    }
    [HttpGet("{noc}/medals/{medalType}")]
    public async Task<IActionResult> GetCountryMedalTimeline(
       string noc,
       string medalType)
    {
        var medal = medalType.ToLower();

        var results = await _db.AthleteEvents
            .AsNoTracking()
            .Where(e =>
                e.NOC == noc &&
                e.Medal != null &&
                e.Medal.ToLower() == medal)
            .Select(e => new
            {
                e.Year,
                e.Sport,
                e.Event,
                Athlete = e.Name
            })
            .OrderByDescending(e => e.Year)
            .Take(200) // 🔥 prevent huge response
            .ToListAsync();

        return Ok(results);
    }

}
