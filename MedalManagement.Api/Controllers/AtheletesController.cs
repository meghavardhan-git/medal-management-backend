using MedalManagement.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/athletes")]
public class AthletesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AthletesController(AppDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public async Task<IActionResult> GetAthletes(
    int page = 1,
    int pageSize = 20,
    string? search = null,
    string? sort = null
)
    {
        var query = _db.AthleteMedalSummaries.AsQueryable();

  
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a =>
                a.Name.Contains(search) ||
                a.Sport.Contains(search));
        }

   
        query = sort switch
        {
            "gold" => query.OrderByDescending(a => a.Gold),
            "silver" => query.OrderByDescending(a => a.Silver),
            "bronze" => query.OrderByDescending(a => a.Bronze),
            _ => query.OrderByDescending(a => a.Gold + a.Silver + a.Bronze)
        };

        var totalCount = await query.CountAsync();

        var athletes = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            totalCount,
            page,
            pageSize,
            data = athletes
        });
    }


    [HttpGet("top/gold")]
    public async Task<IActionResult> GetTopGoldAthletes()
    {
        return Ok(
            await _db.AthleteMedalSummaries
                .AsNoTracking()
                .OrderByDescending(a => a.Gold)
                .Take(5)
                .ToListAsync()
        );
    }

    [HttpGet("top/silver")]
    public async Task<IActionResult> GetTopSilverAthletes()
    {
        return Ok(
            await _db.AthleteMedalSummaries
                .AsNoTracking()
                .OrderByDescending(a => a.Silver)
                .Take(5)
                .ToListAsync()
        );
    }

    [HttpGet("top/bronze")]
    public async Task<IActionResult> GetTopBronzeAthletes()
    {
        return Ok(
            await _db.AthleteMedalSummaries
                .AsNoTracking()
                .OrderByDescending(a => a.Bronze)
                .Take(5)
                .ToListAsync()
        );
    }
   
    }

