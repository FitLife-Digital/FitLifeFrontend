using System.Net;

namespace FitLifeFrontend.Clients;

public class ApiException(
    HttpStatusCode statusCode,
    string? errorCode,
    string message,
    IReadOnlyDictionary<string, string[]>? validationErrors = null)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string? ErrorCode { get; } = errorCode;
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; } = validationErrors;
}