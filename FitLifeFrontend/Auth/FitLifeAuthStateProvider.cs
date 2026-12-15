using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using FitLifeFrontend.Clients;
using FitLifeFrontend.Models;

namespace FitLifeFrontend.Auth;

public class FitLifeAuthStateProvider(
    TokenStore tokenStore,
    IAuthClient authClient) : AuthenticationStateProvider
{
    private static readonly AuthenticationState AnonymousState =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    public User? CurrentUser { get; private set; }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await tokenStore.EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(tokenStore.AccessToken))
        {
            CurrentUser = null;
            return AnonymousState;
        }

        try
        {
            var user = await authClient.GetMeAsync();
            CurrentUser = user;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.Email),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString())
            };

            if (!string.IsNullOrWhiteSpace(user.MemberId))
            {
                claims.Add(new Claim("memberId", user.MemberId));
            }

            var identity = new ClaimsIdentity(claims, authenticationType: "jwt");
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            await tokenStore.ClearAsync();
            CurrentUser = null;
            return AnonymousState;
        }
        catch
        {
            CurrentUser = null;
            return AnonymousState;
        }
    }

    public async Task MarkUserAsAuthenticatedAsync(TokenResponse tokenResponse)
    {
        await tokenStore.SetTokenAsync(tokenResponse.AccessToken, tokenResponse.ExpiresIn);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task MarkUserAsLoggedOutAsync()
    {
        await tokenStore.ClearAsync();
        CurrentUser = null;
        NotifyAuthenticationStateChanged(Task.FromResult(AnonymousState));
    }
}