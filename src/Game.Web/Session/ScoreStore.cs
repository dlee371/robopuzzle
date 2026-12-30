using System.Text.Json;
using Microsoft.JSInterop;

namespace Game.Web.Session;

/// <summary>
/// The player's best time for each level, saved in the browser's localStorage.
/// If storage is blocked or damaged, scores still work until the page closes.
/// </summary>
public sealed class ScoreStore(IJSRuntime js)
{
    private const string Key = "lab-robot-puzzle.best-times";

    private Dictionary<int, int> _best = [];
    private Task? _loading;

    public event Action? Changed;

    public Task LoadAsync() => _loading ??= ReadAsync();

    public int? BestFor(int levelId) => _best.TryGetValue(levelId, out var cost) ? cost : null;

    /// <summary>Keeps the time if it beats the old one. Returns true when it's a new best.</summary>
    public async Task<bool> RecordAsync(int levelId, int cost)
    {
        await LoadAsync();
        if (BestFor(levelId) <= cost) return false;

        _best[levelId] = cost;
        Changed?.Invoke();
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(_best));
        }
        catch (JSException)
        {
            // Private windows and full storage can refuse. The score stays in memory.
        }
        return true;
    }

    private async Task ReadAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (json is null) return;
            var saved = JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? [];
            _best = saved.Where(entry => entry.Value > 0).ToDictionary();
        }
        catch (Exception error) when (error is JSException or JsonException)
        {
            // Storage is blocked, or something else changed the saved text. Start fresh.
        }
        Changed?.Invoke();
    }
}
