using Microsoft.JSInterop;

namespace EventEaseApp.Services;

/// <summary>
/// Thin wrapper over the browser's localStorage / sessionStorage. Storage can
/// be unavailable (private browsing, quota exceeded); failures are logged and
/// swallowed so the app keeps working with in-memory state only.
/// </summary>
public class BrowserStorage(IJSRuntime js, ILogger<BrowserStorage> logger)
{
    public async Task<string?> GetAsync(StorageArea area, string key)
    {
        try
        {
            return await js.InvokeAsync<string?>($"{Name(area)}.getItem", key);
        }
        catch (JSException ex)
        {
            logger.LogWarning(ex, "Could not read {Key} from {Storage}", key, Name(area));
            return null;
        }
    }

    public async Task SetAsync(StorageArea area, string key, string value)
    {
        try
        {
            await js.InvokeVoidAsync($"{Name(area)}.setItem", key, value);
        }
        catch (JSException ex)
        {
            logger.LogWarning(ex, "Could not write {Key} to {Storage}; data is kept in memory only", key, Name(area));
        }
    }

    public async Task RemoveAsync(StorageArea area, string key)
    {
        try
        {
            await js.InvokeVoidAsync($"{Name(area)}.removeItem", key);
        }
        catch (JSException ex)
        {
            logger.LogWarning(ex, "Could not remove {Key} from {Storage}", key, Name(area));
        }
    }

    private static string Name(StorageArea area) => area == StorageArea.Local ? "localStorage" : "sessionStorage";
}

public enum StorageArea
{
    Local,
    Session
}
