using System.Net.Http.Headers;

namespace FitLifeFrontend.Auth;

public class BearerTokenHandler(TokenStore tokenStore) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        await tokenStore.EnsureInitializedAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(tokenStore.AccessToken)
            && request.Headers.Authorization is null)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}