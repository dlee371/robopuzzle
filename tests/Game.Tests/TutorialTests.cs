using Game.Core;
using Game.Web.Session;
using static Game.Core.Reagent;
using static Game.Tests.Programs;

namespace Game.Tests;

public class TutorialTests
{
    [Fact]
    public void Following_every_step_solves_level_1_at_par()
    {
        Command[] program = Optimal[1];
        for (var done = 0; done < program.Length; done++)
        {
            var step = Tutorial.StepFor(program[..done]);
            Assert.Equal(done + 1, step.Number);
            Assert.Equal(program[done].Target, step.Target);
        }

        Assert.True(Tutorial.StepFor(program).PointsAtPlay);
        Assert.Equal(17, Simulator.Run(Levels.Find(Tutorial.LevelId)!, program).Cost);
    }

    [Fact]
    public void A_wrong_volume_gets_specific_help() =>
        Assert.Contains("exactly 50", Tutorial.StepFor([Pick, Draw(S1, 40)]).Text);

    [Fact]
    public void A_wrong_or_extra_command_asks_for_an_undo()
    {
        Assert.Contains("Command 1", Tutorial.StepFor([Eject]).Text);
        Assert.Contains("Command 5", Tutorial.StepFor([.. Optimal[1], Pick]).Text);
    }
}
