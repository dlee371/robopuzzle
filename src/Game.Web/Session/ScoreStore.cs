using System.Text.Json;

namespace Game.Web.Session;

/// <summary>
/// The player's best time for each level, saved in the browser's localStorage.
/// If storage is blocked or damaged, scores still work until the page closes.
/// </summary>
public sealed class ScoreStore(BrowserStorage storage)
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
        await storage.WriteAsync(Key, JsonSerializer.Serialize(_best));
        return true;
    }

    private async Task ReadAsync()
    {
        try
        {
            if (await storage.ReadAsync(Key) is not { } json) return;
            var saved = JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? [];
            _best = saved.Where(entry => entry.Value > 0).ToDictionary();
        }
        catch (JsonException)
        {
            // Something else changed the saved text. Start fresh.
        }
        Changed?.Invoke();
    }
}
