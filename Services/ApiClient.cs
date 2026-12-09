using System.Net.Http.Headers;
using System.Net.Http.Json;
using PlatformWellSync.Dtos;

namespace PlatformWellSync.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task LoginAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("api/Account/Login",
            new { username, password });
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<string>();

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<PlatformDto>> GetPlatformsAsync(string endpoint)
    {
        var platforms = await _http.GetFromJsonAsync<List<PlatformDto>>(endpoint);
        return platforms ?? new List<PlatformDto>();
    }
}