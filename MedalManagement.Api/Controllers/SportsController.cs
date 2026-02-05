using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/sports")]
public class SportsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetSports()
    {
        return Ok(DummyData.Sports);
    }

    [HttpGet("{name}")]
    public IActionResult GetSport(string name)
    {
        var sport = DummyData.Sports
            .FirstOrDefault(s => s.Name == name);

        return sport == null ? NotFound() : Ok(sport);
    }
}
