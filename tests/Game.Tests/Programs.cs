using Game.Core;

namespace Game.Tests;

/// <summary>Short ways to write commands and levels, so tests read like the rules.</summary>
internal static class Programs
{
    public static readonly Command Pick = new PickUpTip();
    public static readonly Command Eject = new EjectTip();
    public static Command Draw(Reagent source, int volume) => new Aspirate(source, volume);
    public static Command Drop(string well) => new Dispense(Well.Parse(well));

    public static Level LevelWith(params (Reagent Reagent, string Well, int Volume)[] deliveries) =>
        new(99, "Test", "", deliveries.Select(d => new Delivery(d.Reagent, Well.Parse(d.Well), d.Volume)));

    /// <summary>A best-cost program for each of levels 1 to 6.</summary>
    public static readonly IReadOnlyDictionary<int, Command[]> Optimal = new Dictionary<int, Command[]>
    {
        [1] = [Pick, Draw(Reagent.S1, 50), Drop("A1"), Eject],
        [2] = [Pick, Draw(Reagent.S1, 100), Drop("A1"), Drop("A2"), Eject],
        [3] = [Pick, Draw(Reagent.S1, 180), Drop("A1"), Drop("A2"),
               Draw(Reagent.S1, 120), Drop("A3"), Drop("A4"), Drop("A5"), Eject],
        [4] = [Pick, Draw(Reagent.S2, 150), Drop("B1"), Drop("A2"), Drop("B3"), Eject,
               Pick, Draw(Reagent.S1, 150), Drop("A1"), Drop("B2"), Drop("A3"), Eject],
        [5] = [Pick, Draw(Reagent.S2, 150), Drop("A1"), Drop("A2"), Drop("A3"), Eject,
               Pick, Draw(Reagent.S1, 50), Drop("A1"), Eject,
               Pick, Draw(Reagent.S1, 50), Drop("A2"), Eject,
               Pick, Draw(Reagent.S1, 50), Drop("A3"), Eject],
        [6] = [Pick, Draw(Reagent.S1, 200), Drop("A1"), Drop("C1"),
               Draw(Reagent.S1, 200), Drop("A4"), Drop("B6"), Drop("D4"), Eject],
    };
}
