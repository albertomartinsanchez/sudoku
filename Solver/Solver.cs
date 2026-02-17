using System.Diagnostics;

public static class Solver
{
    private static int? _printOrigin;

    public static bool TrySolve(Sudoku sudoku)
    {
        if (sudoku.IsSolved)
        {
            return true;
        }

        var emptyCell = sudoku.FirstEmptyCell;
        if (emptyCell == null)
            return false;

        for (int i = 1; i <= 9; i++)
        {
            emptyCell.Value = i;

            if (!sudoku.GetRow(emptyCell).IsValid()
                || !sudoku.GetColumn(emptyCell).IsValid()
                || !sudoku.GetSection(emptyCell).IsValid())
            {

                Debug.WriteLine($"Invalid value {i} at cell ({emptyCell.Row}, {emptyCell.Column}). Backtracking...");
                PrintOnTop(sudoku);

                continue;
            }

            if (TrySolve(sudoku))
                return true;
        }

        emptyCell.Value = null; // backtrack reset
        return false;
    }


    public static void PrintOnTop(Sudoku sudoku)
    {
        _printOrigin ??= Console.CursorTop;
        Console.SetCursorPosition(0, _printOrigin.Value);
        sudoku.Print();
        Console.WriteLine();
    }
}
