using CSharpLib;
using CSharpLib.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Y2025.Day09;

public static class Solver
{
    public static long Part1()
    {
        var redTiles = LoadRedTiles("Data.txt");
        var rectangles = GetRectangles(redTiles);
        return rectangles.Select(r => r.Area()).Max();
    }

    public static long Part2()
    {
        var redTiles = LoadRedTiles("Data.txt");
        var compressedTiles = GeometryUtils.CompressCoordinates(redTiles).ToList();
        var tiles = GeometryUtils.Contour(compressedTiles);
        GeometryUtils.FloodFill(tiles, 100, 100);

        var compressedRectangles = GetRectangles(compressedTiles).ToList();
        List<int> candidates = [];
        for(var i = 0; i < compressedRectangles.Count; i++)
        {
            var ok = true;
            var r = compressedRectangles[i];
            foreach(var (x, y) in Edges(r))
            {
                if (!tiles.Contains((x, y)))
                {
                    ok = false;
                    break;
                }
            }
            if (ok)
            {
                candidates.Add(i);
            }
        }

        var maxArea = 0;
        var rectangles = GetRectangles(redTiles).ToList();
        for (var i = 0; i < candidates.Count; i++)
        {
            var r = rectangles[candidates[i]];
            maxArea = Math.Max(maxArea, (int)r.Area());
        }
        return maxArea;
    }

    private static void Present(HashSet<(int, int)> redTiles) //, List<Rectangle> rectangles, List<HLine> horizontalEdges, List<VLine> verticalEdges)
    {
        var minX = redTiles.Select(p => p.Item1).Min();
        var maxX = redTiles.Select(p => p.Item1).Max();
        var minY = redTiles.Select(p => p.Item2).Min();
        var maxY = redTiles.Select(p => p.Item2).Max();
        for (var y = minY; y <= maxY; y++)
        {
            for (var x = minX; x <= maxX; x++)
            {
                //var p = new Point(x, y);
                if (redTiles.Contains((x, y)))
                {
                    Console.Write("R");
                }
                else
                {
                    Console.Write(".");
                }
            }
            Console.WriteLine();
        }
    }

    private static List<(int, int)> Edges(Rectangle r)
    {
        var result = new List<(int, int)>();
        for (var x = Math.Min(r.X1, r.X2); x <= Math.Max(r.X1, r.X2); x++)
        {
            result.Add((x, r.Y1));
            result.Add((x, r.Y2));
        }
        for (var y = Math.Min(r.Y1, r.Y2); y <= Math.Max(r.Y1, r.Y2); y++)
        {
            result.Add((r.X1, y));
            result.Add((r.X2, y));
        }
        return result;
    }
    private static List<(int, int)> LoadRedTiles(string fileName)
    {
        return [.. new DataLoader(2025, 9).ReadStrings(fileName).Select(s => s.Split(',')).Select(s => { var l = s.Select(int.Parse).ToList(); return (l[0], l[1]); })];
    }

    private static IEnumerable<Rectangle> GetRectangles(List<(int, int)> redTiles)
    {
        for (var i = 0; i < redTiles.Count - 1; i++)
        {
            for (var j = i + 1; j < redTiles.Count; j++)
            {
                yield return new Rectangle(redTiles[i].Item1, redTiles[i].Item2, redTiles[j].Item1, redTiles[j].Item2);
            }
        }
    }

    class Rectangle(int x1, int y1, int x2, int y2)
    {
        public int X1 { get; } = x1;
        public int Y1 { get; } = y1;
        public int X2 { get; } = x2;
        public int Y2 { get; } = y2;
        public long Area()
        {
            long dx = Math.Abs(X2 - X1) + 1;
            long dy = Math.Abs(Y2 - Y1) + 1;
            return dx * dy;
        }
    }
}
