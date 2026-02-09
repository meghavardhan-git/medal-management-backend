using MedalManagement.Api.Data;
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
        var athlete = await _db.AthleteMedalSummaries
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());

        if (athlete == null)
            return NotFound();

        return Ok(new
        {
            athlete.Name,
            athlete.Country,
            athlete.Sport,
            Medals = new
            {
                athlete.Gold,
                athlete.Silver,
                athlete.Bronze
            },
            Highlight = "Olympic medalist with outstanding international performance."
        });
    }
}
