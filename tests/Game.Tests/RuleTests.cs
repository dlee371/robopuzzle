using Game.Core;
using static Game.Core.Reagent;
using static Game.Tests.Programs;

namespace Game.Tests;

/// <summary>Each numbered rule from the design, with cases that pass and cases that fail.</summary>
public class RuleTests
{
    private static readonly Level OneWell = LevelWith((S1, "A1", 50));
    private static readonly Level TwoWells = LevelWith((S1, "A1", 50), (S1, "A2", 50));
    private static readonly Level SharedWell = LevelWith((S1, "A1", 50), (S2, "A1", 50), (S2, "A2", 50));

    private static RunResult Run(Level level, params Command[] program) => Simulator.Run(level, program);

    private static void AssertFails(ErrorCode code, int atIndex, RunResult result)
    {
        Assert.Equal(Outcome.Failed, result.Outcome);
        Assert.Equal(code, result.Error!.Code);
        Assert.Equal(atIndex, result.FailedIndex);
        Assert.NotEmpty(result.Error.Message);
    }

    // Rule 1: one tip, at most 200 µL, positive volumes

    [Fact]
    public void Rule1_200_is_allowed() =>
        Assert.Equal(200, Run(OneWell, Pick, Draw(S1, 200)).FinalState.Tip!.Volume);

    [Theory]
    [InlineData(201)]
    [InlineData(int.MaxValue)]
    public void Rule1_more_than_200_is_not(int volume) =>
        AssertFails(ErrorCode.TipOverfilled, 1, Run(OneWell, Pick, Draw(S1, volume)));

    [Fact]
    public void Rule1_200_across_two_aspirates_is_allowed() =>
        Assert.Equal(200, Run(OneWell, Pick, Draw(S1, 150), Draw(S1, 50)).FinalState.Tip!.Volume);

    [Fact]
    public void Rule1_201_across_two_aspirates_is_not() =>
        AssertFails(ErrorCode.TipOverfilled, 2, Run(OneWell, Pick, Draw(S1, 150), Draw(S1, 51)));

    [Fact]
    public void Rule1_the_smallest_volume_is_1() =>
        Assert.Equal(1, Run(OneWell, Pick, Draw(S1, 1)).FinalState.Tip!.Volume);

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Rule1_volumes_must_be_positive(int volume) =>
        AssertFails(ErrorCode.VolumeNotPositive, 1, Run(OneWell, Pick, Draw(S1, volume)));

    // Rule 2: tips are needed, one at a time

    [Fact]
    public void Rule2_a_new_tip_can_follow_an_ejected_one() =>
        Assert.NotNull(Run(OneWell, Pick, Eject, Pick).FinalState.Tip);

    [Fact]
    public void Rule2_cannot_aspirate_without_a_tip() =>
        AssertFails(ErrorCode.NoTip, 0, Run(OneWell, Draw(S1, 50)));

    [Fact]
    public void Rule2_cannot_dispense_without_a_tip() =>
        AssertFails(ErrorCode.NoTip, 0, Run(OneWell, Drop("A1")));

    [Fact]
    public void Rule2_cannot_eject_without_a_tip() =>
        AssertFails(ErrorCode.NoTip, 0, Run(OneWell, Eject));

    [Fact]
    public void Rule2_cannot_hold_two_tips() =>
        AssertFails(ErrorCode.AlreadyHoldingTip, 1, Run(OneWell, Pick, Pick));

    // Rule 3: dispensing delivers exactly what the well needs

    [Fact]
    public void Rule3_delivers_the_exact_amount()
    {
        var state = Run(TwoWells, Pick, Draw(S1, 120), Drop("A1")).FinalState;
        Assert.Equal(70, state.Tip!.Volume);
        Assert.Equal(new Delivery(S1, Well.Parse("A1"), 50), Assert.Single(state.ContentsOf(TwoWells, Well.Parse("A1"))));
    }

    [Theory]
    [InlineData("H12")]
    [InlineData("A2")]
    public void Rule3_the_well_must_need_the_reagent(string well) =>
        AssertFails(ErrorCode.ReagentNotNeeded, 2, Run(SharedWell, Pick, Draw(S1, 50), Drop(well)));

    [Fact]
    public void Rule3_cannot_deliver_twice() =>
        AssertFails(ErrorCode.AlreadyDelivered, 3, Run(TwoWells, Pick, Draw(S1, 100), Drop("A1"), Drop("A1")));

    [Fact]
    public void Rule3_the_tip_must_hold_enough() =>
        AssertFails(ErrorCode.NotEnoughLiquid, 2, Run(OneWell, Pick, Draw(S1, 49), Drop("A1")));

    [Fact]
    public void Rule3_a_fresh_tip_has_nothing_to_dispense() =>
        AssertFails(ErrorCode.TipEmpty, 1, Run(OneWell, Pick, Drop("A1")));

    // Rule 4: one reagent per tip

    [Fact]
    public void Rule4_an_emptied_tip_can_refill_with_the_same_reagent() =>
        Assert.Equal(Outcome.Complete,
            Run(TwoWells, Pick, Draw(S1, 50), Drop("A1"), Draw(S1, 50), Drop("A2"), Eject).Outcome);

    [Fact]
    public void Rule4_cannot_mix_reagents() =>
        AssertFails(ErrorCode.DifferentReagent, 2, Run(SharedWell, Pick, Draw(S1, 50), Draw(S2, 50)));

    [Fact]
    public void Rule4_applies_even_after_the_tip_is_empty() =>
        AssertFails(ErrorCode.DifferentReagent, 3, Run(SharedWell, Pick, Draw(S1, 50), Drop("A1"), Draw(S2, 50)));

    // Rule 5: contamination

    [Fact]
    public void Rule5_an_empty_well_keeps_the_tip_clean() =>
        Assert.False(Run(OneWell, Pick, Draw(S1, 50), Drop("A1")).FinalState.Tip!.IsContaminated);

    private static readonly Command[] SecondSplash =
        [Pick, Draw(S1, 50), Drop("A1"), Eject, Pick, Draw(S2, 50), Drop("A1")];

    [Fact]
    public void Rule5_a_filled_well_gets_its_reagent_but_contaminates_the_tip()
    {
        var state = Run(SharedWell, SecondSplash).FinalState;
        Assert.Equal(2, state.ContentsOf(SharedWell, Well.Parse("A1")).Count());
        Assert.True(state.Tip!.IsContaminated);
    }

    [Fact]
    public void Rule5_a_contaminated_tip_cannot_aspirate() =>
        AssertFails(ErrorCode.TipContaminated, 7, Run(SharedWell, [.. SecondSplash, Draw(S2, 50)]));

    [Fact]
    public void Rule5_a_contaminated_tip_cannot_dispense() =>
        AssertFails(ErrorCode.TipContaminated, 7, Run(SharedWell, [.. SecondSplash, Drop("A2")]));

    [Fact]
    public void Rule5_an_empty_contaminated_tip_can_be_ejected() =>
        Assert.Null(Run(SharedWell, [.. SecondSplash, Eject]).FinalState.Tip);

    [Fact]
    public void Rule5_and_6_a_contaminated_tip_with_liquid_is_stuck_and_the_message_names_the_cause()
    {
        Command[] stuck = [Pick, Draw(S1, 50), Drop("A1"), Eject, Pick, Draw(S2, 100), Drop("A1")];
        Assert.True(Run(SharedWell, stuck).Steps[^1].Succeeded);

        AssertFails(ErrorCode.TipContaminated, 7, Run(SharedWell, [.. stuck, Drop("A2")]));
        var ejected = Run(SharedWell, [.. stuck, Eject]);
        AssertFails(ErrorCode.LiquidWouldBeWasted, 7, ejected);
        Assert.Contains("A1", ejected.Error!.Message);
        Assert.Contains("50 µL", ejected.Error.Message);
    }

    // Rule 6: no waste

    [Fact]
    public void Rule6_an_empty_tip_can_be_ejected() =>
        Assert.Equal(Outcome.Complete, Run(OneWell, Pick, Draw(S1, 50), Drop("A1"), Eject).Outcome);

    [Fact]
    public void Rule6_a_tip_with_liquid_cannot() =>
        AssertFails(ErrorCode.LiquidWouldBeWasted, 3, Run(OneWell, Pick, Draw(S1, 51), Drop("A1"), Eject));

    // Rule 7: completion

    [Fact]
    public void Rule7_a_held_tip_means_incomplete()
    {
        var result = Run(OneWell, Pick, Draw(S1, 50), Drop("A1"));
        Assert.Equal(Outcome.Incomplete, result.Outcome);
        Assert.Empty(result.Missing);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Rule7_an_unfilled_well_means_incomplete_and_is_listed()
    {
        var result = Run(TwoWells, Pick, Draw(S1, 50), Drop("A1"), Eject);
        Assert.Equal(Outcome.Incomplete, result.Outcome);
        Assert.Equal(Well.Parse("A2"), Assert.Single(result.Missing).Well);
    }

    [Fact]
    public void Rule7_an_empty_program_is_incomplete() =>
        Assert.Equal(Outcome.Incomplete, Run(OneWell).Outcome);

    // Rule 8: the first error stops the run

    [Fact]
    public void Rule8_nothing_runs_after_an_error_and_the_failed_command_is_free()
    {
        var result = Run(OneWell, Pick, Drop("A1"), Draw(S1, 50), Drop("A1"), Eject);
        AssertFails(ErrorCode.TipEmpty, 1, result);
        Assert.Equal(2, result.Steps.Count);
        Assert.Equal(2, result.Cost);
        Assert.Equal(Deck.TipRack, result.FinalState.Position);
    }

    [Fact]
    public void Stepping_does_not_change_the_state_it_was_given()
    {
        var before = GameState.Start;
        Simulator.Step(OneWell, before, Pick);
        Assert.Null(before.Tip);
        Assert.Equal(0, before.Cost);
    }
}
