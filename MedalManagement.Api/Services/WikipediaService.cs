using System.Net;
using System.Text.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MedalManagement.Api.Services
{
    public class WikipediaService
    {
        private readonly HttpClient _http;

        public WikipediaService(HttpClient http)
        {
            _http = http;
            // Wikipedia requires a User-Agent; set a safe default (adjust contact if needed)
            if (!_http.DefaultRequestHeaders.UserAgent.TryParseAdd("MedalManagement.Api/1.0 (email@example.com)"))
            {
                // ignore if header can't be set
            }
        }

        public async Task<Models.WikiSummary?> GetSummary(string title, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(title))
                return null;

            try
            {
                var encoded = Uri.EscapeDataString(title.Trim());
                var summaryUrl = $"https://en.wikipedia.org/api/rest_v1/page/summary/{encoded}";

                using var resp = await _http.GetAsync(summaryUrl, cancellationToken);
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadAsStringAsync(cancellationToken);
                    return JsonSerializer.Deserialize<Models.WikiSummary>(json);
                }

                // If page not found, fallback to search API to find the best matching title
                if (resp.StatusCode == HttpStatusCode.NotFound)
                {
                    var searchUrl = $"https://en.wikipedia.org/w/api.php?action=query&list=search&srsearch={encoded}&format=json&utf8=1";
                    using var searchResp = await _http.GetAsync(searchUrl, cancellationToken);
                    if (!searchResp.IsSuccessStatusCode)
                        return null;

                    var searchJson = await searchResp.Content.ReadAsStringAsync(cancellationToken);
                    using var doc = JsonDocument.Parse(searchJson);
                    if (!doc.RootElement.TryGetProperty("query", out var query) ||
                        !query.TryGetProperty("search", out var searchArr) ||
                        searchArr.GetArrayLength() == 0)
                    {
                        return null;
                    }

                    var first = searchArr[0];
                    if (!first.TryGetProperty("title", out var titleEl))
                        return null;

                    var foundTitle = titleEl.GetString();
                    if (string.IsNullOrWhiteSpace(foundTitle))
                        return null;

                    // Request summary for the found title
                    var foundEncoded = Uri.EscapeDataString(foundTitle);
                    var foundSummaryUrl = $"https://en.wikipedia.org/api/rest_v1/page/summary/{foundEncoded}";
                    using var foundResp = await _http.GetAsync(foundSummaryUrl, cancellationToken);
                    if (!foundResp.IsSuccessStatusCode)
                        return null;

                    var foundJson = await foundResp.Content.ReadAsStringAsync(cancellationToken);
                    return JsonSerializer.Deserialize<Models.WikiSummary>(foundJson);
                }

                // other non-success statuses -> return null so controller returns NotFound
                return null;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // caller cancelled
                throw;
            }
            catch (HttpRequestException)
            {
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}