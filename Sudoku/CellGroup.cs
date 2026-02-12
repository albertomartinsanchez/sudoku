public class CellGroup
{
    public Cell[] Cells { get; }

    public CellGroup(IEnumerable<Cell> cells)
    {
        Cells = cells.ToArray();
    }

    public bool IsValid()
    {
        var values = Cells
            .Where(c => c.Value.HasValue)
            .Select(c => c.Value!.Value)
            .ToList();

        return values.All(v => v >= 1 && v <= 9)
            && values.Distinct().Count() == values.Count;
    }

    public bool IsComplete()
    {
        return Cells.All(c => c.Value.HasValue) && IsValid();
    }
}
