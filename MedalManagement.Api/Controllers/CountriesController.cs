using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/countries")]
public class CountriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CountriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetCountries()
    {
        var countries = await _db.Countries.ToListAsync();
        return Ok(countries);
    }
    [HttpGet("top/gold")]
    public IActionResult GetTopGoldCountries()
    {
        var result = _db.Countries
            .OrderByDescending(c => c.Gold)
            .Take(5)
            .ToList();

        return Ok(result);
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetCountry(string code)
    {
        var country = await _db.Countries.FindAsync(code);
        return country == null ? NotFound() : Ok(country);
    }
    [HttpGet("top/silver")]
    public IActionResult GetTopSilverCountries()
    {
        return Ok(
            _db.Countries
                .OrderByDescending(c => c.Silver)
                .Take(5)
                .ToList()
        );
    }

    [HttpGet("top/bronze")]
    public IActionResult GetTopBronzeCountries()
    {
        return Ok(
            _db.Countries
                .OrderByDescending(c => c.Bronze)
                .Take(5)
                .ToList()
        );
    }

}