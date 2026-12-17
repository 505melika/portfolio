using System.Net.Http.Json;
using Portfolio.Models;

namespace Portfolio.Services;

/// <summary>Loads site.json and artworks.json once and shares them with every page.</summary>
public class ContentService
{
    private readonly HttpClient _http;
    private Task? _loading;

    public ContentService(HttpClient http) => _http = http;

    public Site Site { get; private set; } = new();
    public IReadOnlyList<Artwork> Artworks { get; private set; } = Array.Empty<Artwork>();
    public string? Error { get; private set; }

    public Task EnsureLoadedAsync() => _loading ??= LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            Site = await _http.GetFromJsonAsync<Site>("data/site.json") ?? new Site();
            Artworks = await _http.GetFromJsonAsync<List<Artwork>>("data/artworks.json") ?? new List<Artwork>();
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
    }
}
