using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedalManagement.Api.Controllers
{
    [ApiController]
    [Route("api/analytics")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AnalyticsController(AppDbContext db)
        {
            _db = db;
        }

        // 🔹 BAR CHART DATA
        [HttpGet("country-summary")]
        [Authorize]
        public IActionResult CountrySummary([FromQuery] string filter = "top10")
        {
            IQueryable<object> query = _db.Medalstat
                .GroupBy(x => x.Country_Name)
                .Select(g => new
                {
                    Country = g.Key,
                    TotalMedals = g.Sum(x => x.Total_Medals)
                })
                .OrderByDescending(x => x.TotalMedals);

            if (filter == "top5")
            {
                query = query.Take(5);
            }
            else if (filter == "top10")
            {
                query = query.Take(10);
            }
            // filter=all → no Take()

            return Ok(query.ToList());
        }


        // 🔹 PIE CHART DATA
        [HttpGet("medal-distribution")]
        public IActionResult MedalDistribution()
        {
            var data = new
            {
                Gold = _db.Medalstat.Sum(x => x.Gold),
                Silver = _db.Medalstat.Sum(x => x.Silver),
                Bronze = _db.Medalstat.Sum(x => x.Bronze)
            };

            return Ok(data);
        }


        [HttpGet("medal-distribution/{country}")]
        [Authorize]
        public IActionResult MedalDistributionByCountry(string country)
        {
            var data = _db.Medalstat
                .Where(x => x.Country_Name == country)
                .GroupBy(x => x.Country_Name)
                .Select(g => new
                {
                    Country = g.Key,
                    Gold = g.Sum(x => x.Gold),
                    Silver = g.Sum(x => x.Silver),
                    Bronze = g.Sum(x => x.Bronze)
                })
                .FirstOrDefault();

            if (data == null)
                return NotFound($"No data found for country: {country}");

            return Ok(data);
        }

    }
}
