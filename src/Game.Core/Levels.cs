namespace Game.Core;

/// <summary>The eight levels of the game.</summary>
public static class Levels
{
    public static IReadOnlyList<Level> All { get; } =
    [
        new(1, "First Drop", "The basic cycle", Each(Reagent.S1, 50, "A1"), 17),

        new(2, "Two for One", "Multi-dispensing", Each(Reagent.S1, 50, "A1", "A2"), 19),

        new(3, "Full Tip", "Tip capacity", Each(Reagent.S1, 60, "A1", "A2", "A3", "A4", "A5"), 33),

        new(4, "Clean Hands", "Changing tips",
            [.. Each(Reagent.S1, 50, "A1", "A3", "B2"), .. Each(Reagent.S2, 50, "A2", "B1", "B3")], 49),

        new(5, "Second Splash", "Contamination",
            [.. Each(Reagent.S1, 50, "A1", "A2", "A3"), .. Each(Reagent.S2, 50, "A1", "A2", "A3")], 98),

        new(6, "Odd Sizes", "Grouping loads",
            [
                .. Each(Reagent.S1, 120, "A1"),
                .. Each(Reagent.S1, 80, "C1"),
                .. Each(Reagent.S1, 100, "A4"),
                .. Each(Reagent.S1, 60, "D4"),
                .. Each(Reagent.S1, 40, "B6"),
            ], 34),

        new(7, "Checkerboard", "Planning at scale",
            Block(rows: 4, columns: 6).Select(well =>
                new Delivery((well.Row + well.Column) % 2 == 1 ? Reagent.S1 : Reagent.S2, well, 25))),

        new(8, "Assay Day", "Everything together",
            [
                .. Block(rows: 4, columns: 6).Select(well => new Delivery(Reagent.S1, well, 25)),
                .. Each(Reagent.S2, 25, "A1", "B1", "C1", "D1"),
                .. Each(Reagent.S3, 25, "A6", "B6", "C6", "D6"),
            ]),
    ];

    public static Level? Find(int id) => All.FirstOrDefault(level => level.Id == id);

    private static IEnumerable<Delivery> Each(Reagent reagent, int volume, params string[] wells) =>
        wells.Select(name => new Delivery(reagent, Well.Parse(name), volume));

    private static IEnumerable<Well> Block(int rows, int columns) =>
        from row in Enumerable.Range(0, rows)
        from column in Enumerable.Range(1, columns)
        select new Well(row, column);
}
