using System.Text.Json;

namespace Game.Core;

public enum ParKind
{
    /// <summary>The exact solver proved nothing is faster.</summary>
    Optimal,

    /// <summary>The best answer the heuristic solver found. A faster one might exist.</summary>
    BestKnown,
}

/// <summary>The solution the optimizer saved for one level.</summary>
public sealed record Par(int LevelId, ParKind Kind, int Cost, IReadOnlyList<Command> Program);

/// <summary>Reads and writes the saved pars. ParBuilder writes the file, and the website reads it.</summary>
public static class ParFile
{
    private sealed record Entry(int Level, string Kind, int Cost, string[] Program);

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static string Write(IEnumerable<Par> pars) =>
        JsonSerializer.Serialize(
            pars.Select(par => new Entry(par.LevelId, par.Kind.ToString(), par.Cost, [.. par.Program.Select(ToText)])),
            Options);

    public static IReadOnlyList<Par> Read(string json) =>
    [
        .. JsonSerializer.Deserialize<Entry[]>(json, Options)!.Select(entry =>
            new Par(entry.Level, Enum.Parse<ParKind>(entry.Kind), entry.Cost, [.. entry.Program.Select(FromText)])),
    ];

    private static string ToText(Command command) => command switch
    {
        PickUpTip => "pick",
        Aspirate a => $"aspirate {a.Source} {a.Volume}",
        Dispense d => $"dispense {d.Well}",
        EjectTip => "eject",
        _ => throw new ArgumentException($"Unknown command: {command}", nameof(command)),
    };

    private static Command FromText(string text) => text.Split(' ') switch
    {
        ["pick"] => new PickUpTip(),
        ["aspirate", var source, var volume] => new Aspirate(Enum.Parse<Reagent>(source), int.Parse(volume)),
        ["dispense", var well] => new Dispense(Well.Parse(well)),
        ["eject"] => new EjectTip(),
        _ => throw new FormatException($"'{text}' is not a command."),
    };
}
