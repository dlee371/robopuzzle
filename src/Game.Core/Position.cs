namespace Game.Core;

/// <summary>A place on the deck, in whole grid squares.</summary>
public readonly record struct Position(int X, int Y)
{
    /// <summary>Both axes move at once, so a trip costs only its longer axis.</summary>
    public int TravelCostTo(Position other) =>
        Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
}
