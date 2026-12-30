using Game.Core;

namespace Game.Optimizer;

/// <summary>
/// Finds a provably fastest program with Dijkstra's algorithm. It always explores the cheapest
/// unexplored situation first, so the first finished one it reaches can't be beaten.
/// </summary>
public static class ExactSolver
{
    /// <summary>Everything that affects what can happen next. Cost is left out on purpose.</summary>
    private readonly record struct Key(Position Position, bool HasTip, Reagent? Reagent, int Volume, bool Contaminated, ulong Delivered)
    {
        public static Key Of(GameState s) =>
            new(s.Position, s.Tip is not null, s.Tip?.Reagent, s.Tip?.Volume ?? 0, s.Tip?.IsContaminated ?? false, s.Delivered);
    }

    private sealed record Node(GameState State, Node? Previous, Command? Command);

    public static IReadOnlyList<Command> Solve(Level level)
    {
        var queue = new PriorityQueue<Node, int>();
        var best = new Dictionary<Key, int> { [Key.Of(GameState.Start)] = 0 };
        queue.Enqueue(new Node(GameState.Start, null, null), 0);

        while (queue.TryDequeue(out var node, out var cost))
        {
            if (cost > best[Key.Of(node.State)]) continue; // A cheaper route got here first.
            if (Simulator.IsComplete(level, node.State)) return ProgramTo(node);

            foreach (var command in Candidates(level, node.State))
            {
                var step = Simulator.Step(level, node.State, command);
                if (!step.Succeeded) continue;

                var key = Key.Of(step.State);
                if (best.TryGetValue(key, out var known) && known <= step.State.Cost) continue;
                best[key] = step.State.Cost;
                queue.Enqueue(new Node(step.State, node, command), step.State.Cost);
            }
        }

        throw new InvalidOperationException($"Level {level.Id} has no solution.");
    }

    /// <summary>Commands worth trying. The simulator decides which of them are legal.</summary>
    private static IEnumerable<Command> Candidates(Level level, GameState state)
    {
        if (state.Tip is not { } tip)
        {
            yield return new PickUpTip();
            yield break;
        }

        yield return new EjectTip();
        if (tip.IsContaminated) yield break;

        foreach (var group in state.Missing(level).GroupBy(d => d.Reagent))
        {
            if (tip.Reagent is { } held && held != group.Key) continue;

            foreach (var delivery in group)
                yield return new Dispense(delivery.Well);

            foreach (var total in SubsetTotals(group))
                if (total > tip.Volume)
                    yield return new Aspirate(group.Key, total - tip.Volume);
        }
    }

    /// <summary>
    /// Every total up to a full tip that some set of deliveries adds up to. Other totals can be
    /// skipped: liquid can't be wasted, so any extra could be aspirated on the next visit instead.
    /// </summary>
    private static IEnumerable<int> SubsetTotals(IEnumerable<Delivery> deliveries)
    {
        var totals = new SortedSet<int> { 0 };
        foreach (var delivery in deliveries)
            totals.UnionWith(totals.Select(t => t + delivery.Volume).Where(t => t <= Simulator.TipCapacity).ToArray());
        return totals;
    }

    private static IReadOnlyList<Command> ProgramTo(Node last)
    {
        var commands = new List<Command>();
        for (var node = last; node.Command is not null; node = node.Previous!)
            commands.Add(node.Command);
        commands.Reverse();
        return commands;
    }
}
