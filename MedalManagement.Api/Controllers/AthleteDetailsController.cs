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

    [HttpGet("{name}")]
    public async Task<IActionResult> GetAthleteDetails(string name)
    {
        var athlete = await _db.Athletes.FirstOrDefaultAsync(a => a.Name == name);
        if (athlete == null) return NotFound();

        var details = new AthleteDetails
        {
            Name = athlete.Name,
            Sport = athlete.Sport,
            Country = athlete.Country,
            Image = athlete.Image,
            Highlight = "Olympic medalist with outstanding international performance.",
            Medals = new MedalSummary
            {
                Gold = 1,
                Silver = 0,
                Bronze = 1
            }
        };

        return Ok(details);
    }
}
