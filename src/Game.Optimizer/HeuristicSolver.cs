using Game.Core;

namespace Game.Optimizer;

/// <summary>
/// Finds a good program for levels too big to search completely. It starts with a simple valid
/// order of deliveries and keeps making small changes. Early on it sometimes accepts a worse
/// order, which helps it escape dead ends (this is called simulated annealing).
/// It can't prove its answer is the best.
/// </summary>
public static class HeuristicSolver
{
    private const double HotTemperature = 4.0;
    private const double ColdTemperature = 0.15;

    /// <summary>Runs several independent searches and keeps the best. The same seed always gives the same answer.</summary>
    public static IReadOnlyList<Command> Solve(Level level, int seed = 2027, int searches = 8, int changesPerSearch = 60_000)
    {
        var results = new (List<Command> Program, int Cost)[searches];
        Parallel.For(0, searches, i => results[i] = Search(level, new Random(seed + i), changesPerSearch));
        return results.MinBy(result => result.Cost).Program;
    }

    private static (List<Command> Program, int Cost) Search(Level level, Random random, int changes)
    {
        var order = Enumerable.Range(0, level.Deliveries.Count).ToArray();
        var cost = CostOf(level, order);
        var bestOrder = order;
        var bestCost = cost;

        for (var i = 0; i < changes; i++)
        {
            var temperature = HotTemperature * Math.Pow(ColdTemperature / HotTemperature, (double)i / changes);
            var candidate = Change(order, random);
            var candidateCost = CostOf(level, candidate);

            var worseBy = candidateCost - cost;
            if (worseBy > 0 && random.NextDouble() >= Math.Exp(-worseBy / temperature)) continue;

            order = candidate;
            cost = candidateCost;
            if (cost >= bestCost) continue;
            bestOrder = order;
            bestCost = cost;
        }

        return (ProgramPlanner.Plan(level, bestOrder), bestCost);
    }

    /// <summary>The simulator is the judge, so an invalid plan can never be accepted.</summary>
    private static int CostOf(Level level, int[] order)
    {
        var result = Simulator.Run(level, ProgramPlanner.Plan(level, order));
        return result.Outcome == Outcome.Complete
            ? result.Cost
            : throw new InvalidOperationException($"The planner made an invalid program: {result.Error?.Message}");
    }

    /// <summary>Makes one random change: swap two deliveries, reverse a stretch, or move a stretch.</summary>
    private static int[] Change(int[] order, Random random)
    {
        var changed = order.ToArray();
        var a = random.Next(order.Length);
        var b = random.Next(order.Length);
        var (low, high) = a < b ? (a, b) : (b, a);

        switch (random.Next(3))
        {
            case 0:
                (changed[a], changed[b]) = (changed[b], changed[a]);
                return changed;
            case 1:
                Array.Reverse(changed, low, high - low + 1);
                return changed;
            default:
                var stretch = order[low..(Math.Min(high, low + 7) + 1)];
                var rest = order.Except(stretch).ToList();
                rest.InsertRange(random.Next(rest.Count + 1), stretch);
                return [.. rest];
        }
    }
}
