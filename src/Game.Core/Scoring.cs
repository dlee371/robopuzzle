namespace Game.Core;

public static class Scoring
{
    /// <summary>Stars for a valid solution: 3 at or below par, 2 within 15% of it, otherwise 1.</summary>
    public static int Stars(int cost, int par)
    {
        if (cost <= par) return 3;
        // Whole numbers only, so 15% never suffers from decimal rounding.
        return cost * 100 <= par * 115 ? 2 : 1;
    }
}
