using System.Text.Json;
using Microsoft.JSInterop;

namespace FitLifeFrontend.Auth;

public class TokenStore(IJSRuntime js)
{
    private const string StorageKey = "fitlife.auth.token";
    private bool _initialized;

    public string? AccessToken { get; private set; }
    public DateTimeOffset? ExpiresAtUtc { get; private set; }

    public async Task EnsureInitializedAsync(CancellationToken ct = default)
    {
        if (_initialized) return;

        try
        {
            var raw = await js.InvokeAsync<string?>("localStorage.getItem", ct, StorageKey);
            if (!string.IsNullOrWhiteSpace(raw))
            {
                var stored = JsonSerializer.Deserialize<StoredToken>(raw);
                if (stored is not null && stored.ExpiresAtUtc > DateTimeOffset.UtcNow)
                {
                    AccessToken = stored.AccessToken;
                    ExpiresAtUtc = stored.ExpiresAtUtc;
                }
                else
                {
                    await js.InvokeVoidAsync("localStorage.removeItem", ct, StorageKey);
                }
            }
        }
        catch
        {
            // Ignorer JS-interop fejl under evt. pre-init
        }
        finally
        {
            _initialized = true;
        }
    }

    public async Task SetTokenAsync(string accessToken, int expiresInSeconds, CancellationToken ct = default)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(expiresInSeconds - 30, 0));
        AccessToken = accessToken;
        ExpiresAtUtc = expiresAt;
        _initialized = true;

        var payload = JsonSerializer.Serialize(new StoredToken(accessToken, expiresAt));
        await js.InvokeVoidAsync("localStorage.setItem", ct, StorageKey, payload);
    }

    public async Task ClearAsync(CancellationToken ct = default)
    {
        AccessToken = null;
        ExpiresAtUtc = null;
        _initialized = true;

        await js.InvokeVoidAsync("localStorage.removeItem", ct, StorageKey);
    }

    private sealed record StoredToken(string AccessToken, DateTimeOffset ExpiresAtUtc);
}