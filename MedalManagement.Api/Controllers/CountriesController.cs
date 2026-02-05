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

    [HttpGet("{code}")]
    public async Task<IActionResult> GetCountry(string code)
    {
        var country = await _db.Countries.FindAsync(code);
        return country == null ? NotFound() : Ok(country);
    }
}