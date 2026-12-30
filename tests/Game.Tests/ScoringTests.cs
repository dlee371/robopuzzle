using Game.Core;

namespace Game.Tests;

public class ScoringTests
{
    [Theory]
    [InlineData(17, 17, 3)]
    [InlineData(16, 17, 3)]
    [InlineData(18, 17, 2)]
    [InlineData(19, 17, 2)]
    [InlineData(20, 17, 1)]
    [InlineData(115, 100, 2)] // exactly 15%
    [InlineData(116, 100, 1)]
    public void Stars_follow_the_15_percent_rule(int cost, int par, int expected) =>
        Assert.Equal(expected, Scoring.Stars(cost, par));
}
