using MedalManagement.Api.Data;
using MedalManagement.Api.Models;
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
        public IActionResult CountrySummary(
     [FromQuery] string filter = "top10",
     [FromQuery] int? year = null)
        {
            IQueryable<MedalStat> baseQuery = _db.Medalstat.AsQueryable();

            // Year filter
            if (year.HasValue)
            {
                baseQuery = baseQuery.Where(x => x.Year == year.Value);
            }

            var groupedQuery = baseQuery
                .GroupBy(x => x.Country_Name)
                .Select(g => new
                {
                    Country = g.Key,
                    TotalMedals = g.Sum(x => x.Total_Medals)
                });

            // Apply Top filter FIRST
            if (filter == "top5")
                groupedQuery = groupedQuery.Take(5);
            else if (filter == "top10")
                groupedQuery = groupedQuery.Take(10);

            // Apply ordering LAST
            groupedQuery = groupedQuery.OrderByDescending(x => x.TotalMedals);

            return Ok(groupedQuery.ToList());
        }
        //PIE Chart Data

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
        public IActionResult MedalDistributionByCountry(
     string country,
     [FromQuery] int? year = null)
        {
            IQueryable<MedalStat> query = _db.Medalstat
                .Where(x => x.Country_Name == country);

            // Optional year filter
            if (year.HasValue)
            {
                query = query.Where(x => x.Year == year.Value);
            }

            var data = query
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
                return NotFound($"No data found for {country}");

            return Ok(data);
        }
        [HttpGet("years")]
        [Authorize]
        public IActionResult GetYears()
        {
            var years = _db.Medalstat
                .Where(x => x.Year > 0)
                .Select(x => x.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            return Ok(years);
        }


    
    [HttpGet("host-info/{year}")]


        [HttpGet("host-info/{year}")]

        [Authorize]
        public IActionResult GetHostInfo(int year)
        {
            var host = _db.Medalstat
                .Where(x => x.Year == year)
                .Select(x => new
                {
                    Year = x.Year,
                    HostCountry = x.Host_country,
                    HostCity = x.Host_city
                })
                .FirstOrDefault();

            if (host == null)
                return NotFound("Host data not found for selected year");

            return Ok(host);
        }

    }
}