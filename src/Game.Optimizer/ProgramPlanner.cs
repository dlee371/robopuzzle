using Game.Core;

namespace Game.Optimizer;

/// <summary>
/// Turns an order of deliveries into a full program: when to change tips, and how to group
/// deliveries into loads. The heuristic solver then only has to search for a good order.
/// </summary>
public static class ProgramPlanner
{
    public static List<Command> Plan(Level level, IReadOnlyList<int> order)
    {
        var program = new List<Command>();
        var filled = new HashSet<Well>();
        var start = 0;

        while (start < order.Count)
        {
            // One tip serves deliveries until the reagent changes or a filled well contaminates it.
            var reagent = level.Deliveries[order[start]].Reagent;
            var batch = new List<Delivery>();
            var contaminated = false;
            while (start < order.Count && !contaminated && level.Deliveries[order[start]].Reagent == reagent)
            {
                var delivery = level.Deliveries[order[start++]];
                contaminated = !filled.Add(delivery.Well);
                batch.Add(delivery);
            }

            program.Add(new PickUpTip());
            foreach (var load in SplitIntoLoads(reagent, batch))
            {
                program.Add(new Aspirate(reagent, load.Sum(d => d.Volume)));
                program.AddRange(load.Select(d => new Dispense(d.Well)));
            }
            program.Add(new EjectTip());
        }

        return program;
    }

    /// <summary>
    /// Finds the best places to return for a refill, keeping the deliveries in order.
    /// best[i] is the least travel needed to finish the first i deliveries.
    /// </summary>
    private static List<List<Delivery>> SplitIntoLoads(Reagent reagent, List<Delivery> batch)
    {
        var source = Deck.Source(reagent);
        var best = new int[batch.Count + 1];
        var loadStart = new int[batch.Count + 1];
        Array.Fill(best, int.MaxValue, 1, batch.Count);

        for (var from = 0; from < batch.Count; from++)
        {
            var arrive = from == 0 ? 0 : Deck.PositionOf(batch[from - 1].Well).TravelCostTo(source);
            var cost = best[from] + arrive + new Aspirate(reagent, 1).ActionCost;
            var position = source;
            var volume = 0;

            for (var to = from; to < batch.Count; to++)
            {
                volume += batch[to].Volume;
                if (volume > Simulator.TipCapacity) break;
                var well = Deck.PositionOf(batch[to].Well);
                cost += position.TravelCostTo(well);
                position = well;
                if (cost >= best[to + 1]) continue;
                best[to + 1] = cost;
                loadStart[to + 1] = from;
            }
        }

        var loads = new List<List<Delivery>>();
        for (var end = batch.Count; end > 0; end = loadStart[end])
            loads.Insert(0, batch[loadStart[end]..end]);
        return loads;
    }
}
