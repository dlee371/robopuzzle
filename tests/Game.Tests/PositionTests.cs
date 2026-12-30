using Game.Core;

namespace Game.Tests;

public class PositionTests
{
    [Theory]
    [InlineData(0, 0, 0, 0, 0)]
    [InlineData(0, 0, 0, 2, 2)]
    [InlineData(0, 2, 2, 0, 2)]
    [InlineData(13, 7, 0, 0, 13)]
    public void Travel_costs_the_longer_axis(int x1, int y1, int x2, int y2, int expected) =>
        Assert.Equal(expected, new Position(x1, y1).TravelCostTo(new Position(x2, y2)));
}
