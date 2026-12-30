namespace Game.Core;

/// <summary>One well on the 96-well plate. Row 0 is A, and columns start at 1.</summary>
public readonly record struct Well
{
    public const int RowCount = 8;
    public const int ColumnCount = 12;

    public int Row { get; }
    public int Column { get; }

    public Well(int row, int column)
    {
        if (row is < 0 or >= RowCount) throw new ArgumentOutOfRangeException(nameof(row));
        if (column is < 1 or > ColumnCount) throw new ArgumentOutOfRangeException(nameof(column));
        Row = row;
        Column = column;
    }

    /// <summary>Reads a name such as "A1" or "H12".</summary>
    public static Well Parse(string name)
    {
        if (name.Length is < 2 or > 3 || !int.TryParse(name[1..], out var column))
            throw new FormatException($"'{name}' is not a well name.");
        return new Well(name[0] - 'A', column);
    }

    public override string ToString() => $"{(char)('A' + Row)}{Column}";
}
