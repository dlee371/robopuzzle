using Game.Core;
using Game.Web.Session;
using static Game.Tests.Programs;

namespace Game.Tests;

public class TimelineTests
{
    private static readonly RunResult Level1 = Simulator.Run(Levels.Find(1)!, Optimal[1]);

    [Fact]
    public void Level_1_is_right_at_each_kind_of_moment()
    {
        Assert.Equal(new Position(0, 0), Timeline.At(Level1, 0).RobotAt);
        Assert.Equal(new Position(0, 1), Timeline.At(Level1, 3).RobotAt); // Halfway to S1
        Assert.Equal(0, Timeline.At(Level1, 3).State.Tip!.Volume);
        Assert.Equal(50, Timeline.At(Level1, 4).State.Tip!.Volume);       // At S1
        Assert.Equal(new Position(0, 7), Timeline.At(Level1, 16).RobotAt);
        Assert.Equal(Level1.FinalState, Timeline.At(Level1, 17).State);
        Assert.Equal(Level1.FinalState, Timeline.At(Level1, 500).State);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void The_robot_never_moves_more_than_one_square_a_second(int id)
    {
        var run = Simulator.Run(Levels.Find(id)!, Optimal[id]);
        for (var second = 1; second <= run.Cost; second++)
            Assert.True(Timeline.At(run, second - 1).RobotAt.TravelCostTo(Timeline.At(run, second).RobotAt) <= 1);
    }
}
