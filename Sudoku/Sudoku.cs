public class Sudoku
{
    private readonly Cell[] _cells = new Cell[81];

    public CellGroup[] Rows { get; } = new CellGroup[9];
    public CellGroup[] Columns { get; } = new CellGroup[9];
    public CellGroup[] Sections { get; } = new CellGroup[9];

    public bool IsSolved =>
        Rows.All(r => r.IsComplete())
        && Columns.All(c => c.IsComplete())
        && Sections.All(s => s.IsComplete());

    public Cell? FirstEmptyCell => _cells.FirstOrDefault(c => c.IsEmpty);

    public Sudoku()
    {
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                _cells[r * 9 + c] = new Cell(r, c);

        for (int i = 0; i < 9; i++)
        {
            Rows[i] = new CellGroup(_cells.Where(c => c.Row == i));
            Columns[i] = new CellGroup(_cells.Where(c => c.Column == i));
        }

        for (int sr = 0; sr < 3; sr++)
            for (int sc = 0; sc < 3; sc++)
                Sections[sr * 3 + sc] = new CellGroup(
                    _cells.Where(c => c.Row / 3 == sr && c.Column / 3 == sc));
    }

    public CellGroup GetRow(Cell cell) => Rows[cell.Row];

    public CellGroup GetColumn(Cell cell) => Columns[cell.Column];

    public CellGroup GetSection(Cell cell) => Sections[(cell.Row / 3) * 3 + cell.Column / 3];

    public void Print()
    {
        for (int r = 0; r < 9; r++)
        {
            if (r % 3 == 0 && r > 0)
                Console.WriteLine("------+-------+------");

            for (int c = 0; c < 9; c++)
            {
                if (c % 3 == 0 && c > 0)
                    Console.Write("| ");

                var value = Rows[r].Cells[c].Value;
                Console.Write(value.HasValue ? $"{value} " : "· ");
            }

            Console.WriteLine();
        }
    }
}
