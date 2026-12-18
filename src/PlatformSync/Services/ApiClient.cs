using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PlatformSync.Models;

namespace PlatformSync.Services;

/// <summary>
/// Talks to the AEM Enersol test API.
///
/// Endpoints (from the swagger page):
///   POST api/Account/Login                        body { username, password } → 200 with the bearer token as a plain string
///   GET  api/PlatformWell/GetPlatformWellActual   bearer token → platform array, wells nested under "well"
///   GET  api/PlatformWell/GetPlatformWellDummy    same shape but dates renamed to "lastUpdate" and
///                                                 other keys missing/added, to prove the sync survives it
///
/// Non-200 responses carry an ErrorDto body; failures are surfaced with the
/// API's own message where one is present.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _http;
    private readonly ApiSettings _settings;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public ApiClient(HttpClient http, ApiSettings settings)
    {
        _http = http;
        _settings = settings;
    }

    /// <summary>POSTs the credentials and returns the bearer token.</summary>
    public async Task<string> LoginAsync(CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync(_settings.LoginPath, new
        {
            username = _settings.Username,
            password = _settings.Password,
        }, ct);

        await EnsureSuccessAsync(response, ct);

        // The login endpoint returns the token as a bare string. It may arrive as
        // plain text or as a JSON string literal, so strip quotes if they are there.
        var raw = await response.Content.ReadAsStringAsync(ct);
        var token = raw.StartsWith('"')
            ? JsonSerializer.Deserialize<string>(raw, JsonOptions)
            : raw.Trim();

        return string.IsNullOrWhiteSpace(token)
            ? throw new InvalidOperationException("Login response did not contain a token.")
            : token;
    }

    /// <summary>GETs the real platform/well dataset using the bearer token.</summary>
    public async Task<List<PlatformDto>> GetPlatformWellActualAsync(string bearerToken, CancellationToken ct = default)
        => await GetPlatformWellAsync(_settings.PlatformWellActualPath, bearerToken, ct);

    /// <summary>
    /// GETs the dummy dataset, typed as the swagger's PlatformDummyDto/WellDummyDto
    /// (same keys as the actual payload except the dates are collapsed into lastUpdate).
    /// </summary>
    public async Task<List<PlatformDummyDto>> GetPlatformWellDummyAsync(string bearerToken, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, _settings.PlatformWellDummyPath);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        var response = await _http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, ct);

        var data = await response.Content.ReadFromJsonAsync<List<PlatformDummyDto>>(JsonOptions, ct);
        return data ?? new List<PlatformDummyDto>();
    }

    private async Task<List<PlatformDto>> GetPlatformWellAsync(string path, string bearerToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        var response = await _http.SendAsync(request, ct);
        await EnsureSuccessAsync(response, ct);

        var data = await response.Content.ReadFromJsonAsync<List<PlatformDto>>(JsonOptions, ct);
        return data ?? new List<PlatformDto>();
    }

    /// <summary>
    /// Throws on a non-success status. Where the body carries the API's ErrorDto,
    /// its message is included so failures point at the actual cause.
    /// </summary>
    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        string? apiMessage = null;
        try
        {
            apiMessage = JsonSerializer.Deserialize<ErrorDto>(body, JsonOptions)?.Message;
        }
        catch (JsonException)
        {
            // Body was not the expected ErrorDto; fall back to the status code alone.
        }

        var detail = string.IsNullOrWhiteSpace(apiMessage) ? string.Empty : $": {apiMessage}";
        throw new HttpRequestException(
            $"API call failed with {(int)response.StatusCode} ({response.StatusCode}){detail}");
    }
}

public class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string LoginPath { get; set; } = string.Empty;
    public string PlatformWellActualPath { get; set; } = string.Empty;
    public string PlatformWellDummyPath { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
