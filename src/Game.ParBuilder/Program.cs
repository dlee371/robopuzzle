// Solves every level and saves the answers for the website.
// Run from the repository root: dotnet run -c Release --project src/Game.ParBuilder
using System.Diagnostics;
using Game.Core;
using Game.Optimizer;

const int LastExactLevel = 6;
var path = args.Length > 0 ? args[0] : Path.Combine("src", "Game.Web", "wwwroot", "data", "pars.json");
var pars = new List<Par>();

foreach (var level in Levels.All)
{
    var timer = Stopwatch.StartNew();
    var kind = level.Id <= LastExactLevel ? ParKind.Optimal : ParKind.BestKnown;
    var program = kind == ParKind.Optimal ? ExactSolver.Solve(level) : HeuristicSolver.Solve(level);

    var result = Simulator.Run(level, program);
    if (result.Outcome != Outcome.Complete)
        throw new InvalidOperationException($"Level {level.Id}: the saved solution would not be valid.");

    pars.Add(new Par(level.Id, kind, result.Cost, program));
    Console.WriteLine($"Level {level.Id}: {result.Cost,3} s  {kind,-9}  {program.Count,2} commands  solved in {timer.Elapsed.TotalSeconds:F1} s");
}

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
File.WriteAllText(path, ParFile.Write(pars) + "\n");
Console.WriteLine($"Saved {path}");
