# Sudoku Solver

A Sudoku solver using backtracking, built with .NET 8.

## Projects

- **Sudoku** - Class library containing the puzzle model (`Cell`, `CellGroup`, `Sudoku`)
- **Solver** - Console app that solves a given puzzle using recursive backtracking

## How it works

The solver finds the first empty cell and tries values 1-9. For each value, it checks whether the row, column, and 3x3 section remain valid. If so, it recurses to the next empty cell. If no value works, it resets the cell and backtracks.

Failed iterations are printed in-place to the console so you can watch the solver work.

## Build & Run

```
dotnet build
dotnet run --project Solver
```
