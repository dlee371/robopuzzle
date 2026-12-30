using System.Numerics;

namespace Game.Core;

/// <summary>The tip the robot is holding.</summary>
/// <param name="Reagent">The only reagent this tip has touched, or null for a fresh tip.</param>
/// <param name="ContaminatedAt">The already-filled well that contaminated the tip, or null if it is clean.</param>
public sealed record Tip(Reagent? Reagent = null, int Volume = 0, Well? ContaminatedAt = null)
{
    public bool IsContaminated => ContaminatedAt is not null;
}

/// <summary>
/// A snapshot of the robot and plate. Snapshots never change: each step makes a new one,
/// which lets the UI replay them and the optimizer branch from them.
/// </summary>
/// <param name="Tip">The held tip, or null when the robot has none.</param>
/// <param name="Delivered">One bit for each delivery in the level, set once it is done.</param>
public sealed record GameState(Position Position, Tip? Tip, ulong Delivered, int Cost)
{
    public static GameState Start { get; } = new(Deck.TipRack, null, 0, 0);

    public bool HasDelivered(int deliveryIndex) => (Delivered & (1UL << deliveryIndex)) != 0;

    public int DeliveredCount => BitOperations.PopCount(Delivered);

    /// <summary>What a well holds now.</summary>
    public IEnumerable<Delivery> ContentsOf(Level level, Well well) =>
        level.Deliveries.Where((delivery, index) => delivery.Well == well && HasDelivered(index));

    public IEnumerable<Delivery> Missing(Level level) =>
        level.Deliveries.Where((_, index) => !HasDelivered(index));
}
