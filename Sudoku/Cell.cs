public class Cell
{
    public int Row { get; }
    public int Column { get; }
    public int? Value { get; set; }

    public bool IsEmpty => !Value.HasValue;

    public Cell(int row, int column)
    {
        Row = row;
        Column = column;
    }
}
