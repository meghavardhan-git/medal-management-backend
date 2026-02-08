using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedalManagement.Api.Data;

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
}
