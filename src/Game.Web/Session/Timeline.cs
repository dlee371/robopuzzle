using Game.Core;

namespace Game.Web.Session;

/// <summary>What one robot is doing at one moment.</summary>
public sealed record Moment(GameState State, Position RobotAt, int CommandIndex);

/// <summary>
/// Looks up a run by the clock instead of by command, so two runs can be compared second by second.
/// </summary>
public static class Timeline
{
    public static Moment At(RunResult run, int second)
    {
        var before = GameState.Start;
        for (var i = 0; i < run.Steps.Count; i++)
        {
            var after = run.Steps[i].State;
            if (second < after.Cost)
            {
                var elapsed = second - before.Cost;
                var arrived = elapsed >= before.Position.TravelCostTo(after.Position);
                return arrived
                    ? new Moment(after, after.Position, i)
                    : new Moment(before, Travel(before.Position, after.Position, elapsed), i);
            }
            before = after;
        }
        return new Moment(run.FinalState, run.FinalState.Position, run.Steps.Count - 1);
    }

    /// <summary>Both axes move one square per second until each reaches its target.</summary>
    private static Position Travel(Position from, Position to, int seconds) => new(
        from.X + Math.Clamp(to.X - from.X, -seconds, seconds),
        from.Y + Math.Clamp(to.Y - from.Y, -seconds, seconds));
}
