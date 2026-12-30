using Game.Core;

namespace Game.Web.Session;

/// <summary>
/// Loads the pars that ParBuilder saved. If they can't be loaded, the game still works without them.
/// </summary>
public sealed class ParStore(HttpClient http)
{
    private Task<IReadOnlyList<Par>>? _pars;

    public async Task<Par?> FindAsync(int levelId)
    {
        var pars = await (_pars ??= LoadAsync());
        return pars.FirstOrDefault(par => par.LevelId == levelId);
    }

    private async Task<IReadOnlyList<Par>> LoadAsync()
    {
        try
        {
            return ParFile.Read(await http.GetStringAsync("data/pars.json"));
        }
        catch (Exception error)
        {
            Console.WriteLine($"Pars are unavailable: {error.Message}");
            return [];
        }
    }
}
