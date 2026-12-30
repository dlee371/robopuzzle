using Game.Core;
using static Game.Core.Reagent;
using static Game.Tests.Programs;

namespace Game.Tests;

public class LevelTests
{
    private static Level Get(int id) => Levels.Find(id)!;

    private static int[] CostAfterEachStep(int level, params Command[] program) =>
        Simulator.Run(Get(level), program).Steps.Select(step => step.State.Cost).ToArray();

    [Fact]
    public void Level_1_worked_example() =>
        Assert.Equal([2, 6, 9, 17], CostAfterEachStep(1, Optimal[1]));

    [Fact]
    public void Level_2_worked_example() =>
        Assert.Equal([2, 6, 9, 11, 19], CostAfterEachStep(2, Optimal[2]));

    [Fact]
    public void Level_2_in_the_other_order_costs_20()
    {
        var result = Simulator.Run(Get(2), [Pick, Draw(S1, 100), Drop("A2"), Drop("A1"), Eject]);
        Assert.Equal(Outcome.Complete, result.Outcome);
        Assert.Equal(20, result.Cost);
    }

    [Theory]
    [InlineData(1, 17)]
    [InlineData(2, 19)]
    [InlineData(3, 33)]
    [InlineData(4, 49)]
    [InlineData(5, 98)]
    [InlineData(6, 34)]
    public void A_known_solution_costs_exactly_par(int id, int par)
    {
        var result = Simulator.Run(Get(id), Optimal[id]);
        Assert.Equal(Outcome.Complete, result.Outcome);
        Assert.Equal(par, result.Cost);
        Assert.Equal(par, Get(id).OptimalPar);
    }

    [Theory]
    [InlineData(1, 1, 50)]
    [InlineData(2, 2, 100)]
    [InlineData(3, 5, 300)]
    [InlineData(4, 6, 300)]
    [InlineData(5, 6, 300)]
    [InlineData(6, 5, 400)]
    [InlineData(7, 24, 600)]
    [InlineData(8, 32, 800)]
    public void Levels_need_the_designed_amounts(int id, int deliveries, int totalVolume)
    {
        Assert.Equal(deliveries, Get(id).Deliveries.Count);
        Assert.Equal(totalVolume, Get(id).Deliveries.Sum(d => d.Volume));
    }

    [Fact]
    public void Levels_are_numbered_1_to_8_and_only_7_and_8_lack_a_proven_par()
    {
        Assert.Equal(Enumerable.Range(1, 8), Levels.All.Select(level => level.Id));
        Assert.Equal([7, 8], Levels.All.Where(level => level.OptimalPar is null).Select(level => level.Id));
    }

    [Theory]
    [InlineData("A1", S1)]
    [InlineData("A2", S2)]
    [InlineData("B1", S2)]
    [InlineData("B2", S1)]
    [InlineData("D6", S1)]
    public void Level_7_is_a_checkerboard(string well, Reagent expected) =>
        Assert.Equal(expected, Assert.Single(Get(7).Deliveries, d => d.Well == Well.Parse(well)).Reagent);

    [Fact]
    public void Level_8_adds_S2_to_column_1_and_S3_to_column_6()
    {
        string Wells(Reagent reagent) =>
            string.Join(" ", Get(8).Deliveries.Where(d => d.Reagent == reagent).Select(d => d.Well));
        Assert.Equal("A1 B1 C1 D1", Wells(S2));
        Assert.Equal("A6 B6 C6 D6", Wells(S3));
    }

    [Fact]
    public void The_deck_matches_the_design()
    {
        Assert.Equal(new Position(2, 0), Deck.PositionOf(Well.Parse("A1")));
        Assert.Equal(new Position(13, 7), Deck.PositionOf(Well.Parse("H12")));
        Assert.Equal([2, 3, 4, 5], Enum.GetValues<Reagent>().Select(r => Deck.Source(r).Y));
        Assert.Equal(new Position(0, 0), Deck.TipRack);
        Assert.Equal(new Position(0, 7), Deck.Waste);
    }
}
