namespace Game.Core;

/// <summary>One amount of one reagent that one well needs.</summary>
public sealed record Delivery(Reagent Reagent, Well Well, int Volume);

/// <summary>A puzzle: the deliveries the player must make.</summary>
public sealed class Level
{
    public int Id { get; }
    public string Name { get; }
    public string Teaches { get; }
    public IReadOnlyList<Delivery> Deliveries { get; }

    /// <summary>The proven best cost, or null when only a heuristic answer exists.</summary>
    public int? OptimalPar { get; }

    public Level(int id, string name, string teaches, IEnumerable<Delivery> deliveries, int? optimalPar = null)
    {
        Id = id;
        Name = name;
        Teaches = teaches;
        Deliveries = deliveries.ToArray();
        OptimalPar = optimalPar;

        // GameState records finished deliveries in the 64 bits of a ulong.
        if (Deliveries.Count is 0 or > 64)
            throw new ArgumentException("A level needs 1 to 64 deliveries.", nameof(deliveries));
        if (Deliveries.Any(d => d.Volume is <= 0 or > Simulator.TipCapacity))
            throw new ArgumentException("Each delivery must fit in one tip.", nameof(deliveries));
        if (Deliveries.DistinctBy(d => (d.Reagent, d.Well)).Count() != Deliveries.Count)
            throw new ArgumentException("A well can need each reagent only once.", nameof(deliveries));
    }
}
