namespace Game.Core;

/// <summary>The result of one command. If it failed, <see cref="State"/> is unchanged.</summary>
public sealed record StepResult(Command Command, GameState State, SimulationError? Error)
{
    public bool Succeeded => Error is null;
}

public enum Outcome { Complete, Incomplete, Failed }

/// <summary>The result of a whole program, with every step so it can be animated.</summary>
public sealed record RunResult(
    Outcome Outcome,
    IReadOnlyList<StepResult> Steps,
    GameState FinalState,
    IReadOnlyList<Delivery> Missing)
{
    public int Cost => FinalState.Cost;
    public SimulationError? Error => Steps.LastOrDefault()?.Error;

    /// <summary>The position in the program of the command that failed, or null.</summary>
    public int? FailedIndex => Error is null ? null : Steps.Count - 1;
}

/// <summary>
/// The only place the game's rules live. The UI, the optimizer and the tests all use it.
/// </summary>
public static class Simulator
{
    public const int TipCapacity = 200;

    /// <summary>Runs a program until it ends or a command breaks a rule.</summary>
    public static RunResult Run(Level level, IEnumerable<Command> program)
    {
        var state = GameState.Start;
        var steps = new List<StepResult>();

        foreach (var command in program)
        {
            var step = Step(level, state, command);
            steps.Add(step);
            state = step.State;
            if (!step.Succeeded) break;
        }

        var missing = state.Missing(level).ToArray();
        var outcome = steps.Count > 0 && !steps[^1].Succeeded ? Outcome.Failed
            : IsComplete(level, state) ? Outcome.Complete
            : Outcome.Incomplete;
        return new RunResult(outcome, steps, state, missing);
    }

    /// <summary>A level is complete when every delivery is made and the robot holds no tip.</summary>
    public static bool IsComplete(Level level, GameState state) =>
        state.Tip is null && state.DeliveredCount == level.Deliveries.Count;

    /// <summary>Applies one command and returns a new state. The state passed in never changes.</summary>
    public static StepResult Step(Level level, GameState state, Command command)
    {
        var (next, error) = command switch
        {
            PickUpTip => PickUp(state),
            Aspirate aspirate => Draw(state, aspirate),
            Dispense dispense => Deliver(level, state, dispense),
            EjectTip => Eject(state),
            _ => throw new ArgumentException($"Unknown command: {command}", nameof(command)),
        };

        if (error is not null) return new StepResult(command, state, error);

        var cost = state.Position.TravelCostTo(command.Target) + command.ActionCost;
        return new StepResult(command, next with { Position = command.Target, Cost = state.Cost + cost }, null);
    }

    private static (GameState, SimulationError?) PickUp(GameState state) =>
        state.Tip is not null
            ? Fail(state, ErrorCode.AlreadyHoldingTip,
                "The robot is already holding a tip. Eject it before picking up another.")
            : (state with { Tip = new Tip() }, null);

    private static (GameState, SimulationError?) Draw(GameState state, Aspirate command)
    {
        if (state.Tip is not { } tip)
            return Fail(state, ErrorCode.NoTip, "The robot needs a tip before it can aspirate. Pick one up first.");
        if (tip.IsContaminated)
            return Fail(state, ErrorCode.TipContaminated, ContaminationMessage(tip));
        if (command.Volume <= 0)
            return Fail(state, ErrorCode.VolumeNotPositive, "The volume to aspirate must be at least 1 µL.");
        if (tip.Reagent is { } held && held != command.Source)
            return Fail(state, ErrorCode.DifferentReagent,
                $"This tip has touched {held}, so it can't go into {command.Source}. Use a fresh tip for each reagent.");

        // Subtracting avoids overflow when someone enters an enormous volume.
        if (command.Volume > TipCapacity - tip.Volume)
            return Fail(state, ErrorCode.TipOverfilled, tip.Volume == 0
                ? $"A tip holds at most {TipCapacity} µL, so it can't take {command.Volume} µL."
                : $"A tip holds at most {TipCapacity} µL. It already has {tip.Volume} µL, so there's no room for {command.Volume} µL more.");

        return (state with { Tip = tip with { Reagent = command.Source, Volume = tip.Volume + command.Volume } }, null);
    }

    private static (GameState, SimulationError?) Deliver(Level level, GameState state, Dispense command)
    {
        var well = command.Well;
        if (state.Tip is not { } tip)
            return Fail(state, ErrorCode.NoTip, "The robot needs a tip before it can dispense. Pick one up first.");
        if (tip.IsContaminated)
            return Fail(state, ErrorCode.TipContaminated, ContaminationMessage(tip));
        if (tip.Reagent is not { } reagent)
            return Fail(state, ErrorCode.TipEmpty, "The tip is empty. Aspirate a reagent before dispensing.");

        var index = IndexOfDelivery(level, reagent, well);
        if (index < 0)
            return Fail(state, ErrorCode.ReagentNotNeeded, $"The tip carries {reagent}, but {well} doesn't need {reagent}.");
        if (state.HasDelivered(index))
            return Fail(state, ErrorCode.AlreadyDelivered, $"{well} already has all the {reagent} it needs.");

        var needed = level.Deliveries[index].Volume;
        if (needed > tip.Volume)
            return Fail(state, ErrorCode.NotEnoughLiquid,
                $"{well} needs {needed} µL of {reagent}, but the tip has only {tip.Volume} µL.");

        var wellHasLiquid = state.ContentsOf(level, well).Any();
        return (state with
        {
            Tip = tip with { Volume = tip.Volume - needed, ContaminatedAt = wellHasLiquid ? well : null },
            Delivered = state.Delivered | (1UL << index),
        }, null);
    }

    private static (GameState, SimulationError?) Eject(GameState state)
    {
        if (state.Tip is not { } tip)
            return Fail(state, ErrorCode.NoTip, "There's no tip to eject.");
        if (tip.Volume > 0)
            return Fail(state, ErrorCode.LiquidWouldBeWasted, tip.IsContaminated
                ? ContaminationMessage(tip)
                : $"The tip still holds {tip.Volume} µL of {tip.Reagent}. Dispense it, or aspirate less, so nothing is wasted.");
        return (state with { Tip = null }, null);
    }

    /// <summary>
    /// A contaminated tip that still holds liquid can't be used or ejected, so the real
    /// mistake was earlier. The message points back to it.
    /// </summary>
    private static string ContaminationMessage(Tip tip)
    {
        var cause = $"The tip touched the liquid already in {tip.ContaminatedAt}, so it's contaminated";
        return tip.Volume == 0
            ? $"{cause} and can only be ejected."
            : $"{cause}. It still holds {tip.Volume} µL, which can't be used or thrown away. " +
              $"Go back and arrive at {tip.ContaminatedAt} with only the amount it needs.";
    }

    private static int IndexOfDelivery(Level level, Reagent reagent, Well well)
    {
        for (var i = 0; i < level.Deliveries.Count; i++)
            if (level.Deliveries[i].Reagent == reagent && level.Deliveries[i].Well == well)
                return i;
        return -1;
    }

    private static (GameState, SimulationError?) Fail(GameState state, ErrorCode code, string message) =>
        (state, new SimulationError(code, message));
}
