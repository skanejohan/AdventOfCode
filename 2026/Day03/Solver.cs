using CSharpLib;
using CSharpLib.DataStructures;

namespace Y2026.Day03;

public static class Solver
{
    public static long Part1()
    {
        var grid = new Grid<char>(new DataLoader(2026, 3).ReadEnumerableChars("Data.txt"));
        return CountAlignedSquares(grid);
    }

    public static long Part2()
    {
        var grid = new Grid<char>(new DataLoader(2026, 3).ReadEnumerableChars("Data.txt"));
        return CountAlignedSquares(grid) + CountRotatedSquares(grid);
    }

    public static long CountAlignedSquares(Grid<char> grid)
    {
        var count = 0;
        foreach (var (Row, Col, _) in grid.Where(c => c.Value == '#'))
        {
            for (var c = Col + 1; c < grid.NoOfCols(); c++)
            {
                var offset = c - Col;
                if (HasCell(grid, Row, Col + offset) && HasCell(grid, Row + offset, Col) && HasCell(grid, Row + offset, Col + offset))
                {
                    count++;
                }
            }
        }
        return count;
    }

    public static long CountRotatedSquares(Grid<char> grid)
    {
        var count = 0;
        foreach (var (Row1, Col1, _) in grid.Where(c => c.Value == '#'))
        {
            foreach (var (Row2, Col2, _) in grid.Where(c => c.Value == '#' && c.Row > Row1 && c.Col > Col1))
            {
                var colOffset = Col2 - Col1;
                var rowOffset = Row2 - Row1;
                if (HasCell(grid, Row1 + colOffset, Col1 - rowOffset) && HasCell(grid, Row2 + colOffset, Col2 - rowOffset))
                {
                    count++;
                }
            }
        }

        return count;
    }

    public static bool HasCell(Grid<char> grid, int row, int col)
    {
        return 0 <= row && row < grid.NoOfRows() && 0 <= col && col < grid.NoOfCols() && grid.Get(row, col) == '#';
    }
}
