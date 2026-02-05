using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/countries")]
public class CountriesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCountries()
    {
        return Ok(DummyData.Countries);
    }

    [HttpGet("{code}")]
    public IActionResult GetCountry(string code)
    {
        var country = DummyData.Countries
            .FirstOrDefault(c => c.Code == code);

        return country == null ? NotFound() : Ok(country);
    }
}
