using Game.Core;

namespace Game.Web.Components;

/// <summary>
/// Gives each reagent its own texture, so nobody has to rely on color: S1 is plain, S2 has
/// horizontal stripes, S3 has dots, and S4 has vertical stripes. Each method returns an SVG path.
/// </summary>
public static class ReagentPattern
{
    /// <param name="side">-1 for the left half, 1 for the right half, or 0 for the whole circle.</param>
    public static string InCircle(Reagent reagent, int radius, int side = 0) =>
        Build(reagent, radius / 3.0, radius, radius, side, offset =>
            Math.Sqrt(Math.Max(0, radius * radius - offset * offset)) - radius / 10.0);

    public static string InRectangle(Reagent reagent, int width, int height) =>
        Build(reagent, 8, width / 2.0, height / 2.0, 0, offset => reagent == Reagent.S4 ? height / 2.0 : width / 2.0);

    private static string Build(
        Reagent reagent, double gap, double halfWidth, double halfHeight, int side, Func<double, double> reachAt)
    {
        var parts = new List<string>();
        bool OnSide(double x) => side == 0 || Math.Sign(x) == side;

        switch (reagent)
        {
            case Reagent.S2:
                foreach (var y in Offsets(halfHeight, gap))
                    parts.Add($"M{(side > 0 ? 0 : -reachAt(y)):0.#} {y:0.#}H{(side < 0 ? 0 : reachAt(y)):0.#}");
                break;
            case Reagent.S3:
                foreach (var y in Offsets(halfHeight, gap))
                    foreach (var x in Offsets(halfWidth, gap))
                        if (OnSide(x) && Math.Abs(x) < reachAt(y))
                            parts.Add($"M{x:0.#} {y:0.#}h0");
                break;
            case Reagent.S4:
                foreach (var x in Offsets(halfWidth, gap))
                    if (OnSide(x))
                        parts.Add($"M{x:0.#} {-reachAt(x):0.#}V{reachAt(x):0.#}");
                break;
        }
        return string.Join("", parts);
    }

    private static IEnumerable<double> Offsets(double half, double gap)
    {
        for (var offset = gap / 2; offset < half - gap / 4; offset += gap)
        {
            yield return offset;
            yield return -offset;
        }
    }
}
