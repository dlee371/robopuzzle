using Microsoft.JSInterop;

namespace Game.Web.Session;

/// <summary>
/// Reads and writes localStorage. Browsers can refuse, for example in some private windows,
/// so a failure is treated as "nothing saved" and never stops the game.
/// </summary>
public sealed class BrowserStorage(IJSRuntime js)
{
    public async Task<string?> ReadAsync(string key)
    {
        try
        {
            return await js.InvokeAsync<string?>("localStorage.getItem", key);
        }
        catch (JSException)
        {
            return null;
        }
    }

    public async Task WriteAsync(string key, string value)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", key, value);
        }
        catch (JSException)
        {
            // Nothing to do: the value still lives in memory for this visit.
        }
    }
}
