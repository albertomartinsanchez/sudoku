using System.Diagnostics;

internal class Program
{
    private static void Main(string[] args)
    {
        var sudoku = InitializeSudoku();

        Console.WriteLine("Puzzle:");
        Console.WriteLine("---------------------");

        sudoku.Print();
        Console.WriteLine();

        if (sudoku.IsSolved)
        {
            Console.WriteLine("Already solved.");

            return;
        }

        Console.WriteLine("Thinking...");
        Console.WriteLine("---------------------");

        if (Solver.TrySolve(sudoku))
        {
            Console.WriteLine("Solved:");
            Console.WriteLine("---------------------");

            sudoku.Print();
        }
        else
        {
            Console.WriteLine("Couldn't find a valid solution.");
        }

        Console.ReadKey();
    }

    private static Sudoku InitializeSudoku()
    {
        var sudoku = new Sudoku();

        // Example puzzle: set some initial values (0-indexed)
        sudoku.Rows[0].Cells[0].Value = 3;
        sudoku.Rows[0].Cells[4].Value = 5;
        sudoku.Rows[0].Cells[6].Value = 8;

        sudoku.Rows[1].Cells[2].Value = 2;
        sudoku.Rows[1].Cells[7].Value = 6;

        sudoku.Rows[2].Cells[0].Value = 1;
        sudoku.Rows[2].Cells[1].Value = 5;
        sudoku.Rows[2].Cells[4].Value = 6;
        sudoku.Rows[2].Cells[8].Value = 3;

        sudoku.Rows[3].Cells[7].Value = 5;
        sudoku.Rows[3].Cells[8].Value = 8;

        sudoku.Rows[4].Cells[0].Value = 8;
        sudoku.Rows[4].Cells[2].Value = 6;
        sudoku.Rows[4].Cells[4].Value = 3;
        sudoku.Rows[4].Cells[7].Value = 2;

        sudoku.Rows[5].Cells[2].Value = 9;
        sudoku.Rows[5].Cells[8].Value = 4;

        sudoku.Rows[6].Cells[2].Value = 1;
        sudoku.Rows[6].Cells[3].Value = 8;

        sudoku.Rows[7].Cells[3].Value = 1;
        sudoku.Rows[7].Cells[6].Value = 4;
        sudoku.Rows[7].Cells[7].Value = 7;
        sudoku.Rows[7].Cells[8].Value = 6;

        sudoku.Rows[8].Cells[1].Value = 4;
        sudoku.Rows[8].Cells[3].Value = 3;
        sudoku.Rows[8].Cells[4].Value = 7;
        sudoku.Rows[8].Cells[5].Value = 6;

        return sudoku;
    }
}