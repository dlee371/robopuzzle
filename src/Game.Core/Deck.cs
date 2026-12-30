namespace Game.Core;

/// <summary>Where everything sits on the deck.</summary>
public static class Deck
{
    public static readonly Position TipRack = new(0, 0);
    public static readonly Position Waste = new(0, 7);

    /// <summary>Sources S1 to S4 sit at (0, 2) to (0, 5).</summary>
    public static Position Source(Reagent reagent) => new(0, (int)reagent + 1);

    public static Position PositionOf(Well well) => new(well.Column + 1, well.Row);
}
