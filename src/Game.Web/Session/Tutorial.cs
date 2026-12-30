using Game.Core;

namespace Game.Web.Session;

/// <summary>What the tutorial says now, and where on the deck it points.</summary>
/// <param name="Target">The place to highlight, or null to highlight the Play button or nothing.</param>
public sealed record TutorialStep(int Number, string Text, Position? Target, bool PointsAtPlay = false);

/// <summary>
/// The level 1 walkthrough. It works out the step from the player's program,
/// so it stays right even after an undo or a wrong turn.
/// </summary>
public static class Tutorial
{
    public const int LevelId = 1;
    public const int StepCount = 5;

    /// <summary>Shown while the program runs.</summary>
    public static TutorialStep Watching { get; } =
        new(StepCount, "Watch the robot time under the deck. Moving and working both cost seconds.", null);

    private static readonly (Command Command, string Text)[] Script =
    [
        (new PickUpTip(), "Click Tips. The robot needs a clean tip before it can touch any liquid."),
        (new Aspirate(Reagent.S1, 50), "Click S1, type 50 and choose Add. The robot will draw 50 µL into its tip."),
        (new Dispense(Well.Parse("A1")), "Click well A1. Its dashed outline means it still needs 50 µL of S1."),
        (new EjectTip(), "Click Waste to throw the used tip away. Every level ends with no tip on the robot."),
    ];

    public static TutorialStep StepFor(IReadOnlyList<Command> program)
    {
        for (var i = 0; i < program.Count; i++)
        {
            if (i < Script.Length && program[i] == Script[i].Command) continue;
            var problem = program[i] is Aspirate { Source: Reagent.S1 } && i == 1
                ? "A1 needs exactly 50 µL"
                : $"Command {i + 1} isn't part of this walkthrough";
            return new TutorialStep(Math.Min(i + 1, Script.Length), $"{problem}. Choose Undo, then try again.", null);
        }

        return program.Count < Script.Length
            ? new TutorialStep(program.Count + 1, Script[program.Count].Text, Script[program.Count].Command.Target)
            : new TutorialStep(StepCount, "Your program is ready. Press Play and watch the robot run it.", null, PointsAtPlay: true);
    }
}
