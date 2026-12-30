using Game.Core;

namespace Game.Web.Session;

/// <summary>
/// Plays back a finished simulation. It decides when to show each step, never what happens in it.
/// </summary>
public sealed class Playback(Action onChanged) : IDisposable
{
    /// <summary>Real time for one robot second at 1x speed.</summary>
    private const int MillisecondsPerRobotSecond = 180;

    private RunResult? _run;
    private int _next;
    private CancellationTokenSource? _cancel;
    private bool _pauseRequested;

    public GameState State { get; private set; } = GameState.Start;

    /// <summary>Where the robot is, or is heading. It changes before <see cref="State"/> does.</summary>
    public Position RobotAt { get; private set; } = Deck.TipRack;
    public int MoveMilliseconds { get; private set; }

    /// <summary>The command being carried out now, or null.</summary>
    public int? ActiveIndex { get; private set; }

    public bool IsRunning => _cancel is not null;
    public bool HasStarted => _run is not null;
    public int Speed { get; set; } = 1;

    /// <summary>The outcome, available only once every step has been shown.</summary>
    public RunResult? Result => _run is not null && _next >= _run.Steps.Count && !IsRunning ? _run : null;

    public Task PlayAsync(Func<RunResult> simulate) => AdvanceAsync(simulate, int.MaxValue);

    public Task StepAsync(Func<RunResult> simulate) => AdvanceAsync(simulate, 1);

    /// <summary>Stops after the current command finishes.</summary>
    public void Pause() => _pauseRequested = true;

    public void Reset()
    {
        _cancel?.Cancel();
        _cancel = null;
        _run = null;
        _next = 0;
        State = GameState.Start;
        RobotAt = State.Position;
        MoveMilliseconds = 0;
        ActiveIndex = null;
        onChanged();
    }

    private async Task AdvanceAsync(Func<RunResult> simulate, int count)
    {
        if (IsRunning) return;
        if (Result is not null) Reset();
        _run ??= simulate();

        var cancel = _cancel = new CancellationTokenSource();
        _pauseRequested = false;
        try
        {
            while (count-- > 0 && _next < _run.Steps.Count && !_pauseRequested)
                await ShowAsync(_run.Steps[_next], cancel.Token);
        }
        catch (OperationCanceledException)
        {
            return; // Reset has already put everything back.
        }

        _cancel = null;
        ActiveIndex = null;
        onChanged();
    }

    private async Task ShowAsync(StepResult step, CancellationToken cancel)
    {
        ActiveIndex = _next;
        if (step.Succeeded)
        {
            var travel = State.Position.TravelCostTo(step.State.Position);
            MoveMilliseconds = RealTime(travel);
            RobotAt = step.State.Position;
            onChanged();
            await Task.Delay(MoveMilliseconds, cancel);

            State = step.State;
            onChanged();
            await Task.Delay(RealTime(step.Command.ActionCost), cancel);
        }
        _next++;
    }

    private int RealTime(int robotSeconds) => robotSeconds * MillisecondsPerRobotSecond / Speed;

    public void Dispose() => _cancel?.Cancel();
}
