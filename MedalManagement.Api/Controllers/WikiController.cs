using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;

[ApiController]
[Route("api/wiki")]
public class WikiController : ControllerBase
{
    private readonly HttpClient _http;

    public WikiController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient();

        // Wikipedia requires a User-Agent header
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "OlympicsApp/1.0 (your-email@example.com)");
    }

    /// <summary>
    /// Fetch Wikipedia summary + image for an athlete
    /// </summary>
    [HttpGet("athlete/{name}")]
    public async Task<IActionResult> GetAthleteWiki(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "Name is required" });

        try
        {
            // STEP 1: Search Wikipedia for correct title
            var searchUrl =
                $"https://en.wikipedia.org/w/rest.php/v1/search/title?q={Uri.EscapeDataString(name)}&limit=1";

            var searchResponse = await _http.GetAsync(searchUrl);

            if (!searchResponse.IsSuccessStatusCode)
                return NotFound(new { message = $"No Wikipedia result for '{name}'" });

            var searchJson = await searchResponse.Content.ReadAsStringAsync();
            using var searchDoc = JsonDocument.Parse(searchJson);

            if (!searchDoc.RootElement.TryGetProperty("pages", out var pages) ||
                pages.GetArrayLength() == 0)
            {
                return NotFound(new { message = $"No Wikipedia page found for '{name}'" });
            }

            var correctTitle = pages[0].GetProperty("title").GetString();

            if (string.IsNullOrEmpty(correctTitle))
                return NotFound(new { message = $"No valid page title for '{name}'" });

            // STEP 2: Fetch page summary
            var summaryUrl =
                $"https://en.wikipedia.org/api/rest_v1/page/summary/{Uri.EscapeDataString(correctTitle)}";

            var summaryResponse = await _http.GetAsync(summaryUrl);

            if (!summaryResponse.IsSuccessStatusCode)
                return NotFound(new { message = $"Summary not found for '{name}'" });

            var summaryJson = await summaryResponse.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(summaryJson);
            var root = doc.RootElement;

            // Extract image safely
            string? image = null;
            if (root.TryGetProperty("thumbnail", out var thumb) &&
                thumb.TryGetProperty("source", out var src))
            {
                image = src.GetString();
            }

            // Extract page URL safely
            string? pageUrl = null;
            if (root.TryGetProperty("content_urls", out var contentUrls) &&
                contentUrls.TryGetProperty("desktop", out var desktop) &&
                desktop.TryGetProperty("page", out var page))
            {
                pageUrl = page.GetString();
            }

            return Ok(new
            {
                title = correctTitle,
                description = root.TryGetProperty("description", out var d) ? d.GetString() : "",
                summary = root.TryGetProperty("extract", out var e) ? e.GetString() : "",
                image = image ?? "https://via.placeholder.com/300x400?text=No+Image",
                pageUrl
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Failed to fetch Wikipedia data",
                error = ex.Message
            });
        }
    }
}