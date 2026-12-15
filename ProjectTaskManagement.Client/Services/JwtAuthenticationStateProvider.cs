using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly AuthStorageService _authStorage;

    public JwtAuthenticationStateProvider(AuthStorageService authStorage)
    {
        _authStorage = authStorage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var session = await _authStorage.GetSessionAsync();
        if (session is null)
        {
            return new AuthenticationState(Anonymous);
        }

        return new AuthenticationState(BuildPrincipal(session));
    }

    public async Task MarkUserAuthenticatedAsync(LoginResultModel loginResult)
    {
        var session = new AuthSessionModel
        {
            Token = loginResult.Token,
            ExpiresAt = loginResult.ExpiresAt,
            MustChangePassword = loginResult.MustChangePassword,
            User = loginResult.User
        };

        await _authStorage.SaveSessionAsync(session);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal(session))));
    }

    public async Task UpdateCurrentUserAsync(UserProfileModel updatedUser)
    {
        var session = await _authStorage.GetSessionAsync();
        if (session is null)
        {
            return;
        }

        session.User = updatedUser;
        session.MustChangePassword = updatedUser.MustChangePassword;

        await _authStorage.SaveSessionAsync(session);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal(session))));
    }

    public async Task MarkUserLoggedOutAsync()
    {
        await _authStorage.ClearSessionAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    private static ClaimsPrincipal BuildPrincipal(AuthSessionModel session)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, session.User.Id.ToString()),
            new(ClaimTypes.Email, session.User.Email),
            new(ClaimTypes.Name, session.User.FullName),
            new(ClaimTypes.Role, session.User.Role.ToString()),
            new("must_change_password", session.MustChangePassword ? "true" : "false")
        };

        var identity = new ClaimsIdentity(claims, authenticationType: "jwt");
        return new ClaimsPrincipal(identity);
    }
}
