using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpLib.Utils
{
    public static class GeometryUtils
    {
        public static int ManhattanDistance((int X, int Y) p1, (int X, int Y) p2)
        {
            return Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y);
        }

        public static int ManhattanDistance((int X, int Y, int Z) p1, (int X, int Y, int Z) p2)
        {
            return Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y) + Math.Abs(p1.Z - p2.Z);
        }

        public static IEnumerable<Func<int, int, int, (int X, int Y, int Z)>> OrientationFunctions()
        {
            yield return (x, y, z) => (x, y, z);
            yield return (x, y, z) => (y, z, x);
            yield return (x, y, z) => (-y, x, z);
            yield return (x, y, z) => (-x, -y, z);
            yield return (x, y, z) => (y, -x, z);
            yield return (x, y, z) => (z, y, -x);
            yield return (x, y, z) => (z, x, y);
            yield return (x, y, z) => (z, -y, x);
            yield return (x, y, z) => (z, -x, -y);
            yield return (x, y, z) => (-x, y, -z);
            yield return (x, y, z) => (y, x, -z);
            yield return (x, y, z) => (x, -y, -z);
            yield return (x, y, z) => (-y, -x, -z);
            yield return (x, y, z) => (-z, y, x);
            yield return (x, y, z) => (-z, x, -y);
            yield return (x, y, z) => (-z, -y, -x);
            yield return (x, y, z) => (-z, -x, y);
            yield return (x, y, z) => (x, -z, y);
            yield return (x, y, z) => (-y, -z, x);
            yield return (x, y, z) => (-x, -z, -y);
            yield return (x, y, z) => (y, -z, -x);
            yield return (x, y, z) => (x, z, -y);
            yield return (x, y, z) => (-y, z, -x);
            yield return (x, y, z) => (-x, z, y);
        }

        /// <summary>
        /// Determine if a point is in a polygon.
        /// </summary>
        /// <param name="x">point x</param>
        /// <param name="y">point y</param>
        /// <param name="px">polygon x</param>
        /// <param name="py">polygon y</param>
        /// <returns>
        /// 1: point inside polygon
        /// 0: point on polygon
        /// -1: point outside polygon
        /// </returns>
        public static int PointInPolygon(double x, double y, IEnumerable<double> px, IEnumerable<double> py)
        {
            var p = px.Zip(py, (x_, y_) => new { x = x_, y = y_ });
            return p.Zip(p.Skip(1).Concat(p), (a, b) =>
            {
                if (a.y == y && b.y == y)
                    return (a.x <= x && x <= b.x) || (b.x <= x && x <= a.x) ? 0 : 1;
                return a.y <= b.y ?
                    y <= a.y || b.y < y ? 1 : Math.Sign((a.x - x) * (b.y - y) - (a.y - y) * (b.x - x)) :
                    y <= b.y || a.y < y ? 1 : Math.Sign((b.x - x) * (a.y - y) - (b.y - y) * (a.x - x));
            }).Aggregate(-1, (r, v) => r * v);
        }

        public static IEnumerable<(int, int)> CompressCoordinates(IEnumerable<(int, int)> coordinates)
        {
            var result = new List<(int, int)>();

            var xs = coordinates.Select(p => p.Item1).Distinct().OrderBy(x => x);
            var ys = coordinates.Select(p => p.Item2).Distinct().OrderBy(y => y);

            Dictionary<int, int> reverseXIndex = xs
                .Select((item, index) => new { item, index })
                .ToDictionary(x => x.item, x => x.index);

            Dictionary<int, int> reverseYIndex = ys
                .Select((item, index) => new { item, index })
                .ToDictionary(y => y.item, y => y.index);

            foreach (var p in coordinates)
            {
                yield return (reverseXIndex[p.Item1], reverseYIndex[p.Item2]);
            }
        }

        public static HashSet<(int, int)> Contour(List<(int, int)> coordinates)
        {
            var result = new HashSet<(int, int)>();
            for (var i = 0; i < coordinates.Count - 1; i++)
            {
                var p = coordinates[i];
                result.Add((p.Item1, p.Item2));
                for (var j = i + 1; j < coordinates.Count; j++)
                {
                    var q = coordinates[j];
                    result.Add((q.Item1, q.Item2));
                    if (p.Item1 == q.Item1)
                    {
                        for (var k = Math.Min(p.Item2, q.Item2) + 1; k < Math.Max(p.Item2, q.Item2); k++)
                        {
                            result.Add((p.Item1, k));
                        }
                    }
                    else if (p.Item2 == q.Item2)
                    {
                        for (var k = Math.Min(p.Item1, q.Item1) + 1; k < Math.Max(p.Item1, q.Item1); k++)
                        {
                            result.Add((k, p.Item2));
                        }
                    }
                }
            }
            return result;
        }

        public static void FloodFill(HashSet<(int, int)> tiles, int startX, int startY)
        {
            Stack<(int, int)> stack = [];
            HashSet<(int, int)> visited = [];
            stack.Push((startX, startY));
            Fill();

            void Fill()
            {
                while (stack.Count > 0)
                {
                    var (x, y) = stack.Pop();
                    visited.Add((x, y));
                    if (tiles.Contains((x, y)))
                    {
                        continue;
                    }
                    tiles.Add((x, y));
                    if (!visited.Contains((x + 1, y)))
                    {
                        stack.Push((x + 1, y));
                    }
                    if (!visited.Contains((x - 1, y)))
                    {
                        stack.Push((x - 1, y));
                    }
                    if (!visited.Contains((x, y + 1)))
                    {
                        stack.Push((x, y + 1));
                    }
                    if (!visited.Contains((x, y - 1)))
                    {
                        stack.Push((x, y - 1));
                    }
                }
            }
        }


    }
}
