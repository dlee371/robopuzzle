using Game.Core;
using Game.Optimizer;

namespace Game.Tests;

public class OptimizerTests
{
    /// <summary>The pars from the original design. They were found by a separate search.</summary>
    [Theory]
    [InlineData(1, 17)]
    [InlineData(2, 19)]
    [InlineData(3, 33)]
    [InlineData(4, 49)]
    [InlineData(5, 98)]
    [InlineData(6, 34)]
    public void Both_solvers_match_the_designed_pars(int id, int par)
    {
        var level = Levels.Find(id)!;
        Assert.Equal(par, ValidCost(level, ExactSolver.Solve(level)));
        Assert.Equal(par, ValidCost(level, HeuristicSolver.Solve(level, searches: 2, changesPerSearch: 2_000)));
    }

    [Fact]
    public void Heuristic_answers_are_repeatable()
    {
        var level = Levels.Find(8)!;
        IReadOnlyList<Command> Solve() => HeuristicSolver.Solve(level, seed: 5, searches: 2, changesPerSearch: 1_000);
        Assert.Equal(Solve(), Solve());
    }

    private static int ValidCost(Level level, IReadOnlyList<Command> program)
    {
        var result = Simulator.Run(level, program);
        Assert.Equal(Outcome.Complete, result.Outcome);
        return result.Cost;
    }
}

public class BruteForceTests
{
    private const int LevelCount = 40;

    [Fact]
    public void Exact_solver_matches_brute_force_on_random_levels()
    {
        var levels = Enumerable.Range(0, LevelCount).Select(RandomLevel).ToArray();

        // The set must include the hard cases, or agreement would prove little.
        Assert.Contains(levels, l => l.Deliveries.GroupBy(d => d.Well).Any(g => g.Count() > 1));
        Assert.Contains(levels, l => l.Deliveries.GroupBy(d => d.Reagent).Any(g => g.Sum(d => d.Volume) > Simulator.TipCapacity));

        var results = levels.AsParallel().AsOrdered().Select(level => (
            Exact: Simulator.Run(level, ExactSolver.Solve(level)).Cost,
            BruteForce: BruteForceSolver.BestCost(level, volumeStep: 50))).ToArray();

        Assert.All(results, r => Assert.Equal(r.BruteForce, r.Exact));
    }

    /// <summary>Two or three deliveries in a small corner of the plate, so wells often clash.</summary>
    private static Level RandomLevel(int seed)
    {
        var random = new Random(seed);
        var deliveries = new Dictionary<(Reagent, Well), Delivery>();
        while (deliveries.Count < 2 + seed % 2)
        {
            var reagent = (Reagent)random.Next(1, 3);
            var well = new Well(random.Next(3), random.Next(1, 3));
            deliveries[(reagent, well)] = new Delivery(reagent, well, 50 * random.Next(1, 4));
        }
        return new Level(1000 + seed, "Random", "", deliveries.Values);
    }
}

public class SavedParTests
{
    // Read from the website's own folder, so this checks the file players get.
    private static readonly IReadOnlyList<Par> Saved = ParFile.Read(File.ReadAllText(Path.Combine(RepositoryRoot(), "src", "Game.Web", "wwwroot", "data", "pars.json")));

    [Fact]
    public void Every_level_has_a_saved_solution_that_is_valid_and_costs_exactly_its_par()
    {
        Assert.Equal(Levels.All.Select(l => l.Id), Saved.Select(p => p.LevelId));
        Assert.All(Saved, par =>
        {
            var result = Simulator.Run(Levels.Find(par.LevelId)!, par.Program);
            Assert.Equal(Outcome.Complete, result.Outcome);
            Assert.Equal(par.Cost, result.Cost);
        });
    }

    [Fact]
    public void Only_exact_answers_are_called_optimal()
    {
        Assert.Equal([1, 2, 3, 4, 5, 6], Saved.Where(p => p.Kind == ParKind.Optimal).Select(p => p.LevelId));
        Assert.Equal([17, 19, 33, 49, 98, 34], Saved.Take(6).Select(p => p.Cost));
    }

    [Fact]
    public void Writing_and_reading_a_par_keeps_everything()
    {
        var copy = ParFile.Read(ParFile.Write(Saved));
        Assert.Equal(ParFile.Write(Saved), ParFile.Write(copy));
        Assert.Equal(Saved[3].Program, copy[3].Program);
    }

    private static string RepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "LabRobotPuzzle.sln"))) folder = folder.Parent!;
        return folder.FullName;
    }
}
