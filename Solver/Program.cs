var sudoku = new Sudoku();

// Example puzzle: set some initial values (0-indexed)
sudoku.Rows[0].Cells[2].Value = 2;
sudoku.Rows[2].Cells[0].Value = 9;
sudoku.Rows[3].Cells[1].Value = 2;
sudoku.Rows[8].Cells[6].Value = 5;

Console.WriteLine("Puzzle:");
sudoku.Print();
Console.WriteLine();

if (Solver.TrySolve(sudoku))
{
    Console.WriteLine("Solved:");
    sudoku.Print();
}
else
{
    Console.WriteLine("Couldn't find a valid solution.");
}

Console.ReadKey();
