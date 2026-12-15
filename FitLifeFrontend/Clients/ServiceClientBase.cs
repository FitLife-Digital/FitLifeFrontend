using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FitLifeFrontend.Models;

namespace FitLifeFrontend.Clients;

public abstract class ServiceClientBase(HttpClient httpClient)
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected HttpClient Http { get; } = httpClient;

    protected static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct = default)
    {
        if (response.IsSuccessStatusCode) return;

        ApiProblemDetails? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>(JsonOptions, ct);
        }
        catch
        {
            // Fallback hvis svaret ikke er JSON ProblemDetails
        }

        var message = problem?.Detail ?? problem?.Title ?? $"API-fejl ({(int)response.StatusCode})";
        throw new ApiException(response.StatusCode, problem?.Code, message, problem?.Errors);
    }
}