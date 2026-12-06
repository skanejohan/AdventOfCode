using CSharpLib;
using CSharpLib.DataStructures;

namespace Y2026.Day06;

public static class Solver
{
    
    public static long Part1()
    {
        var grid = GetGrid("Data.txt");
        return grid.Get(grid.NoOfRows() / 2, grid.NoOfCols() / 2);
    }

    public static string Part2()
    {
        // grid.Find(1) = 27,4. Replace with 47,30 => a + b * 27 = 47, c + d * 4 = 30
        // grid.Find(2) = 9,33. Replace with 29,59 => a + b * 9 = 29, c + d * 33 = 59
        // grid.Find(3) = 36,9. Replace with 56, 35 => a + b * 36 = 56 , c + d * 9 = 35
        
        // Manual solution of the coordinate system: a = 20, b = 1, c = 26, d = 1

        // grid.Find(2026) = 11,27. Result = 20 + 1 * 11, 26 + 1 * 27 = 31,53

        return "31,53";
    }

    private static Grid<int> GetGrid(string fileName)
    {
        var data = new DataLoader(2026, 6).ReadStrings(fileName);
        var connections = CalculateConnections(data);
        var side = (int)Math.Sqrt(connections.Count);
        var grid = CalculateGrid(connections, side);
        return grid;
    }

    private static Dictionary<int, HashSet<int>> CalculateConnections(IEnumerable<string> data)
    {
        var connections = new Dictionary<int, HashSet<int>>();
        foreach (var line in data)
        {
            var parts = line.Split('-');
            var source = int.Parse(parts[0]);
            var targets = parts[1].Split(',').Select(int.Parse).ToList();
            if (!connections.TryGetValue(source, out var _))
            {
                connections[source] = [];
            }
            connections[source].UnionWith(targets);
            foreach (var target in targets)
            {
                if (!connections.TryGetValue(target, out var _))
                {
                    connections[target] = [];
                }
                connections[target].Add(source);
            }
        }
        return connections;
    }

    private static Grid<int> CalculateGrid(Dictionary<int, HashSet<int>> connections, int side)
    {
        var grid = new Grid<int>(noOfRows: side, noOfCols: side);
        var corners = connections.Where(kvp => kvp.Value.Count == 2).ToHashSet();
        var edges = connections.Where(kvp => kvp.Value.Count == 3).ToHashSet();
        var inner = connections.Except(corners).ToHashSet().Except(edges).ToHashSet();

        // Upper left corner
        var cell = corners.First();
        grid.Set(0, 0, cell.Key);
        corners.Remove(cell);

        // Upper row
        for (var col = 1; col < side - 1; col++)
        {
            cell = edges.First(e => e.Value.Contains(grid.Get(0, col - 1)));
            grid.Set(0, col, cell.Key);
            edges.Remove(cell);
        }

        // Upper right corner
        cell = corners.First(e => e.Value.Contains(grid.Get(0, side - 2)));
        grid.Set(0, side - 1, cell.Key);
        corners.Remove(cell);

        // Left row
        for (var row = 1; row < side - 1; row++)
        {
            cell = edges.First(e => e.Value.Contains(grid.Get(row - 1, 0)));
            grid.Set(row, 0, cell.Key);
            edges.Remove(cell);
        }

        // Lower left corner
        cell = corners.First(e => e.Value.Contains(grid.Get(side - 2, 0)));
        grid.Set(side - 1, 0, cell.Key);
        corners.Remove(cell);

        // Right row
        for (var row = 1; row < side - 1; row++)
        {
            cell = edges.First(e => e.Value.Contains(grid.Get(row - 1, side - 1)));
            grid.Set(row, side - 1, cell.Key);
            edges.Remove(cell);
        }

        // Lower right corner
        cell = corners.First(e => e.Value.Contains(grid.Get(side - 2, side - 1)));
        grid.Set(side - 1, side - 1, cell.Key);
        corners.Remove(cell);

        // Lower row
        for (var col = 1; col < side - 1; col++)
        {
            cell = edges.First(e => e.Value.Contains(grid.Get(side - 1, col - 1)));
            grid.Set(side - 1, col, cell.Key);
            edges.Remove(cell);
        }

        // Inner cells
        for (var row = 1; row < side - 1; row++)
        {
            for (var col = 1; col < side - 1; col++)
            {
                cell = inner.First(e => e.Value.Contains(grid.Get(row, col - 1)) && e.Value.Contains(grid.Get(row - 1, col)));
                grid.Set(row, col, cell.Key);
                inner.Remove(cell);
            }
        }

        return grid;
    }
}

