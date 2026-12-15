using System.Text.Json;
using Microsoft.JSInterop;
using ProjectTaskManagement.Client.Models;

namespace ProjectTaskManagement.Client.Services;

public class AuthStorageService
{
    private const string StorageKey = "taskflow_auth_session";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _jsRuntime;

    public AuthStorageService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<AuthSessionModel?> GetSessionAsync()
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", StorageKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            var session = JsonSerializer.Deserialize<AuthSessionModel>(json, JsonOptions);
            if (session is null ||
                string.IsNullOrWhiteSpace(session.Token) ||
                session.ExpiresAt <= DateTime.UtcNow)
            {
                await ClearSessionAsync();
                return null;
            }

            return session;
        }
        catch (Exception ex) when (ex is JSException or JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    public async Task SaveSessionAsync(AuthSessionModel session)
    {
        var json = JsonSerializer.Serialize(session, JsonOptions);
        await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", StorageKey, json);
    }

    public async Task ClearSessionAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", StorageKey);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException)
        {
        }
    }
}
