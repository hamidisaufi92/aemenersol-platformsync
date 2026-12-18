using System.Text.Json.Serialization;

namespace PlatformSync.Models;

/// <summary>
/// Error payload the API returns on non-200 responses (ErrorDto in the swagger).
/// Used to surface the API's own message instead of a bare status code.
/// </summary>
public class ErrorDto
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("stackTrace")]
    public string? StackTrace { get; set; }

    [JsonPropertyName("innerException")]
    public string? InnerException { get; set; }

    [JsonPropertyName("columnName")]
    public string? ColumnName { get; set; }

    [JsonPropertyName("columnValue")]
    public string? ColumnValue { get; set; }
}
