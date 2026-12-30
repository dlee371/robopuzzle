namespace Game.Core;

/// <summary>One instruction for the robot. Each kind knows where it happens and how long it takes.</summary>
public abstract record Command
{
    public abstract Position Target { get; }
    public abstract int ActionCost { get; }
}

public sealed record PickUpTip : Command
{
    public override Position Target => Deck.TipRack;
    public override int ActionCost => 2;
    public override string ToString() => "Pick up tip";
}

public sealed record Aspirate(Reagent Source, int Volume) : Command
{
    public override Position Target => Deck.Source(Source);
    public override int ActionCost => 2;
    public override string ToString() => $"Aspirate {Volume} µL from {Source}";
}

public sealed record Dispense(Well Well) : Command
{
    public override Position Target => Deck.PositionOf(Well);
    public override int ActionCost => 1;
    public override string ToString() => $"Dispense into {Well}";
}

public sealed record EjectTip : Command
{
    public override Position Target => Deck.Waste;
    public override int ActionCost => 1;
    public override string ToString() => "Eject tip";
}
