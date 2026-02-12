using System.Diagnostics;

public static class Solver
{
    public static bool TrySolve(Sudoku sudoku)
    {
        if (sudoku.IsSolved)
        {
            Debug.WriteLine("Already solved.");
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

                Console.WriteLine("Failed!:");
                sudoku.Print();
                Console.WriteLine();

                continue;
            }

            if (TrySolve(sudoku))
                return true;
        }

        emptyCell.Value = null; // backtrack reset
        return false;
    }
}
