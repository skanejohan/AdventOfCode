using CSharpLib;
using CSharpLib.DataStructures;

namespace Y2026.Day09;

public static class Solver
{
    
    public static long Part1()
    {
        var grid = BuildGrid("Data.txt");

        var cost = 0L;
        foreach (var (Row, Col, Value) in grid)
        {
            cost += (costs[Value] * (1 + Row + 1000 * Col));
        }

        return cost;
    }

    public static long Part2()
    {
        return 0;
    }

    private static Grid<char> BuildGrid(string dataFile)
    {
        var grid = new Grid<char>(new DataLoader(2026, 9).ReadEnumerableChars(dataFile));

        var changed = true;
        while (changed)
        {
            changed = false;
            foreach (var c in grid)
            {
                if (Replace(c))
                {
                    changed = true;
                    break;
                }
            }
        }

        return grid;

        bool Replace((int Row, int Col, char Value) cell)
        {
            if (cell.Value != '.')
            {
                return false;
            }

            var r = R(cell.Row, cell.Col);
            var d = D(cell.Row, cell.Col);
            var l = L(cell.Row, cell.Col);
            var u = U(cell.Row, cell.Col);

            if (CanPlace(r, d, l, u, out var c))
            {
                grid.Set(cell.Row, cell.Col, c);
                return true;
            }

            return false;
        }

        char R(int r, int c) => c < grid.NoOfCols() - 1 ? grid.Get(r, c + 1) : ' ';
        char D(int r, int c) => r < grid.NoOfRows() - 1 ? grid.Get(r + 1, c) : ' ';
        char L(int r, int c) => c > 0 ? grid.Get(r, c - 1) : ' ';
        char U(int r, int c) => r > 0 ? grid.Get(r - 1, c) : ' ';

        bool CanPlace(char r, char d, char l, char u, out char c)
        {
            c = ' ';
            if (CanPlaceF(r, d, l, u)) { c = 'F'; }
            else if (CanPlace7(r, d, l, u)) { c = '7'; }
            else if (CanPlaceL(r, d, l, u)) { c = 'L'; }
            else if (CanPlaceJ(r, d, l, u)) { c = 'J'; }
            else if (CanPlaceMinus(r, d, l, u)) { c = '-'; }
            else if (CanPlacePipe(r, d, l, u)) { c = '|'; }
            return c != ' ';
        }

        bool CanPlaceF(char r, char d, char l, char u) => (BlocksL(l) && BlocksU(u)) || (ConnectsR(r) && ConnectsD(d));
        bool CanPlace7(char r, char d, char l, char u) => (BlocksR(r) && BlocksU(u)) || ConnectsL(l) && ConnectsD(d);
        bool CanPlaceL(char r, char d, char l, char u) => (BlocksL(l) && BlocksD(d)) || ConnectsR(r) && ConnectsU(u);
        bool CanPlaceJ(char r, char d, char l, char u) => (BlocksR(r) && BlocksD(d)) || ConnectsL(l) && ConnectsU(u);
        bool CanPlaceMinus(char r, char d, char l, char u) => (BlocksU(u) && BlocksD(d)) || ConnectsL(l) && ConnectsR(r);
        bool CanPlacePipe(char r, char d, char l, char u) => (BlocksR(r) && BlocksL(l)) || ConnectsD(d) && ConnectsU(u);

        bool BlocksR(char c) => IsOneOf(c, [' ', '#', 'L', '|', 'F']);
        bool BlocksD(char c) => IsOneOf(c, [' ', '#', '7', '-', 'F']);
        bool BlocksL(char c) => IsOneOf(c, [' ', '#', 'J', '|', '7']);
        bool BlocksU(char c) => IsOneOf(c, [' ', '#', 'L', '-', 'J']);
        bool ConnectsR(char c) => IsOneOf(c, ['7', '-', 'J']);
        bool ConnectsD(char c) => IsOneOf(c, ['L', '|', 'J']);
        bool ConnectsL(char c) => IsOneOf(c, ['F', '-', 'L']);
        bool ConnectsU(char c) => IsOneOf(c, ['F', '|', '7']);

        bool IsOneOf(char c, char[] chars) => chars.Contains(c);
    }

    private static readonly Dictionary<char, int> costs = new() { { '.', 0 }, { '#', 0 }, { '|', 2 }, { '-', 3 }, { 'F', 5 }, { '7', 7 }, { 'L', 11 }, { 'J', 13 } };
}

