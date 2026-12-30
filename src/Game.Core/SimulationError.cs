namespace Game.Core;

public enum ErrorCode
{
    AlreadyHoldingTip,
    NoTip,
    VolumeNotPositive,
    TipOverfilled,
    TipContaminated,
    DifferentReagent,
    TipEmpty,
    ReagentNotNeeded,
    AlreadyDelivered,
    NotEnoughLiquid,
    LiquidWouldBeWasted,
}

/// <summary>A broken rule: a code for tests, and a message for players.</summary>
public sealed record SimulationError(ErrorCode Code, string Message);
