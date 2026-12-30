# Lab Robot Puzzle

A browser puzzle game about planning lab automation. You give a pipetting robot a list of commands, press Play, and try to fill a 96-well plate in the fewest robot seconds. Then you compare your run with the optimizer's.

**[Play it in your browser](https://dlee371.github.io/robopuzzle/)**. There's nothing to install and no account.

![Level 8 partway through a run, with the deck on the left and the command list on the right](docs/screenshot.jpg)

This is a simplified teaching model, not a simulation of a real instrument.

## How it was made

I set the goal, rules, levels, limits and test requirements. AI (Claude) wrote the code and tests under my direction. [AI_LOG.md](AI_LOG.md) records what went wrong along the way, how it was found, and what fixed it.

## How the game works

The robot has four commands: pick up a tip, aspirate, dispense and eject the tip. Each one costs travel time plus action time. The eight levels introduce one idea at a time:

- A tip holds 200 µL and works with only one reagent.
- A tip that dispenses into a well that already has liquid is contaminated, and can only be ejected.
- A tip that still holds liquid can't be ejected, because that would waste reagent.

Matching the optimizer's time earns 3 stars, and coming within 15% earns 2.

## Run it yourself

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) on macOS, Windows or Linux.

```bash
dotnet run --project src/Game.Web
```

Then open http://localhost:5187.

Run the tests:

```bash
dotnet test
```

Solve every level again and save the results for the website:

```bash
dotnet run -c Release --project src/Game.ParBuilder
```

## Architecture

| Project | Job |
|---|---|
| `src/Game.Core` | Rules, simulator, levels and scoring. No screen code |
| `src/Game.Optimizer` | Exact and heuristic solvers |
| `src/Game.ParBuilder` | Runs the solvers and saves the results as JSON |
| `src/Game.Web` | The website, built with Blazor WebAssembly and SVG |
| `tests/Game.Tests` | Automated tests |

- **The rules live in one place.** The website, the optimizer and the tests all use [`Simulator.cs`](src/Game.Core/Simulator.cs), so they can't disagree.
- **Each step creates a new snapshot** instead of changing the last one. That makes replays simple and lets the optimizer explore many futures from one point.
- **The heavy work happens ahead of time.** The website only reads the saved results.
- **There's no server.** Best times are saved in the player's browser.

### The optimizer

- **Exact solver (levels 1 to 6, "Optimal"):** Dijkstra's algorithm. It always explores the cheapest unfinished plan next, so the first finished plan can't be beaten.
- **Heuristic solver (levels 7 and 8, "Best known"):** simulated annealing. It makes many small changes to a valid plan and keeps what helps. It uses a fixed random seed, so results are repeatable, but it can't prove that nothing is faster.

## Testing

GitHub Actions runs all 100 tests on every push, and a failing test blocks the release. They cover:

- Every game rule, with passing and failing cases
- Exact limits, such as 200 µL allowed and 201 µL rejected
- Both solvers against pars from a separate search
- The exact solver against a separate brute-force solver on 40 random small levels
- Every saved solution, replayed through the simulator
- Saved scores when browser storage is blocked or damaged

The screens themselves were checked by hand in a browser, not by automated tests.

## Limitations

- The deck layout and timings are invented.
- The robot has one channel, volumes are always exact, and there's no mixing or limit on supplies.
- Contamination is all or nothing.
- Level 8's best time isn't proven to be the fastest.
- Phones can run the game, but it's designed for laptops and tablets.

## Future ideas

Multi-channel pipettes, serial dilutions, a level editor, leaderboards, accounts, sound, AI features and real lab data.

## What I learned

