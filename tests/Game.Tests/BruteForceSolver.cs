using Game.Core;

namespace Game.Tests;

/// <summary>
/// A second solver, kept deliberately simple and unlike the real one, to check its answers.
/// It walks through every legal program depth-first and only gives up on one when it can no
/// longer beat the best so far. It has no queue, no memory of visited situations, and no
/// shortcut for volumes: it tries every multiple of the step size.
/// </summary>
internal static class BruteForceSolver
{
    public static int BestCost(Level level, int volumeStep)
    {
        // Using a new tip for every delivery always works and never costs more than this.
        var limit = level.Deliveries.Sum(d => 30 + 2 * Deck.PositionOf(d.Well).X);
        return Explore(level, GameState.Start, volumeStep, limit);
    }

    private static int Explore(Level level, GameState state, int volumeStep, int best)
    {
        if (state.Cost >= best) return best;
        if (Simulator.IsComplete(level, state)) return state.Cost;

        foreach (var command in EveryCommand(level, volumeStep))
        {
            var step = Simulator.Step(level, state, command);
            if (step.Succeeded) best = Explore(level, step.State, volumeStep, best);
        }
        return best;
    }

    private static IEnumerable<Command> EveryCommand(Level level, int volumeStep)
    {
        foreach (var well in level.Deliveries.Select(d => d.Well).Distinct()) yield return new Dispense(well);
        yield return new EjectTip();
        yield return new PickUpTip();
        foreach (var reagent in level.Deliveries.Select(d => d.Reagent).Distinct())
            for (var volume = volumeStep; volume <= Simulator.TipCapacity; volume += volumeStep)
                yield return new Aspirate(reagent, volume);
    }
}
