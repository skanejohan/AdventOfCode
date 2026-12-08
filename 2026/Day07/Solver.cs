using CSharpLib;
using System.Security.Cryptography;

namespace Y2026.Day07;

public static class Solver
{
    public static (long, long) Part1()
    {
        var locations = new DataLoader(2026, 7).ReadStrings("Data.txt").Select(Parse).ToList();
        var connections = Solve(locations, []);
        return connections["SHOVEL"];
    }

    public static (long, long) Part2()
    {
        var locations = new DataLoader(2026, 7).ReadStrings("Data.txt").Select(Parse).ToList();
        var connections = Solve(locations, GetRelatedLocations(locations));
        return connections["X"];
    }

    private static Location Parse(string line)
    {
        var parts = line.Split(' ');

        return parts[2] switch
        {
            "at" => ParseAt(),
            "between" => ParseBetween(),
            _ => ParseFrom()
        };

        Location ParseAt()
        {
            var nums = parts[3].Split(',').Select(long.Parse).ToList();
            return new At(parts[0], nums[0], nums[1]);
        }

        Location ParseBetween()
        {
            var l1 = parts[3];
            var l2 = parts[5];
            return new Between(parts[0], l1, l2);
        }

        Location ParseFrom()
        {
            var nums = parts[2].Split(',').Select(long.Parse).ToList();
            return new From(parts[0], nums[0], nums[1], parts[4]);
        }
    }

    private static Dictionary<string, List<From>> GetRelatedLocations(List<Location> locations)
    {
        Dictionary<string, List<From>> result = [];

        Between defB = new("", "", "");
        List<Between> betweens = [.. locations.Select(l => l is Between b ? b : defB).Where(b => b != defB)];

        From defF = new("", 0, 0, "");
        List<From> froms = [.. locations.Select(l => l is From f ? f : defF).Where(f => f != defF)];

        HashSet<string> names = [];
        foreach (var b in betweens)
        {
            names.Add(b.Name);
            names.Add(b.L1);
            names.Add(b.L2);
        }
        foreach (var f in froms)
        {
            names.Add(f.Name);
            names.Add(f.L);
        }
        foreach (var n in names)
        {
            result[n] = [];
        }

        for (var i = 0; i < betweens.Count - 1; i++)
        {
            var b1 = betweens[i];
            for (var j = i + 1; j < betweens.Count; j++)
            {
                var b2 = betweens[j];
                if (b1.Name == b2.Name && b1.L1 == b2.L1)
                {
                    result[b1.L2].Add(new("", 0, 0, b2.L2));
                    result[b2.L2].Add(new("", 0, 0, b1.L2));
                }
                else if (b1.Name == b2.Name && b1.L2 == b2.L2)
                {
                    result[b1.L1].Add(new("", 0, 0, b2.L1));
                    result[b2.L1].Add(new("", 0, 0, b1.L1));
                }
                else if (b1.L1 == b2.L1 && b1.L2 == b2.L2)
                {
                    result[b1.Name].Add(new("", 0, 0, b2.Name));
                    result[b2.Name].Add(new("", 0, 0, b1.Name));
                }
            }
        }

        for (var i = 0; i < froms.Count - 1; i++)
        {
            var f1 = froms[i];
            for (var j = i + 1; j < froms.Count; j++)
            {
                var f2 = froms[j];
                if (f1.Name == f2.Name)
                {
                    result[f1.L].Add(new("", f2.X - f1.X, f2.Y - f1.Y, f2.L));
                    result[f2.L].Add(new("", f1.X - f2.X, f1.Y - f2.Y, f1.L));
                }
                else if (f1.L == f2.L)
                {
                    result[f1.Name].Add(new("", f2.X - f1.X, f2.Y - f1.Y, f2.Name));
                    result[f2.Name].Add(new("", f1.X - f2.X, f1.Y - f2.Y, f1.Name));
                }
            }
        }

        result = result.Where(kvp => kvp.Value.Count > 0).ToDictionary();
        return result;
    }

    private static Dictionary<string, (long, long)> Solve(List<Location> locations, Dictionary<string, List<From>> identicalLocations)
    {
        var changed = true;
        Dictionary<string, (long, long)> coordinates = [];
        while (changed)
        {
            changed = false;
            foreach (var location in locations)
            {
                switch (location)
                {
                    case At a:
                        HandleA(a);
                        break;
                    case From f:
                        HandleF(f);
                        break;
                    case Between b:
                        HandleB(b);
                        break;
                }
            }
        }
        return coordinates;

        void HandleA(At a)
        {
            if (!coordinates.TryGetValue(a.Name, out var _))
            {
                Set(a.Name, a.X, a.Y);
            }
        }

        void HandleF(From f)
        {
            (long, long)? lValue = coordinates.TryGetValue(f.L, out var vl) ? vl : null;
            (long, long)? nameValue = coordinates.TryGetValue(f.Name, out var v) ? v : null;
            if (nameValue is null)
            {
                if (lValue is not null)
                {
                    Set(f.Name, lValue.Value.Item1 + f.X, lValue.Value.Item2 + f.Y);
                }
                else
                {
                    HandleIdentical(f.Name);
                }
            }
            if (lValue is null)
            {
                if (nameValue is not null)
                {
                    Set(f.L, nameValue.Value.Item1 - f.X, nameValue.Value.Item2 - f.Y);
                }
                else
                {
                    HandleIdentical(f.L);
                }
            }
        }

        void HandleB(Between b)
        {
            (long, long)? l1Value = coordinates.TryGetValue(b.L1, out var vl1) ? vl1 : null;
            (long, long)? l2Value = coordinates.TryGetValue(b.L2, out var vl2) ? vl2 : null;
            (long, long)? nameValue = coordinates.TryGetValue(b.Name, out var v) ? v : null;
            if (nameValue is null)
            {
                if (l1Value is not null && l2Value is not null)
                {
                    Set(b.Name, (l1Value.Value.Item1 + l2Value.Value.Item1) / 2, (l1Value.Value.Item2 + l2Value.Value.Item2) / 2);
                }
                else
                {
                    HandleIdentical(b.Name);
                }
            }
            else if (l1Value is null)
            {
                if (nameValue is not null && l2Value is not null)
                {
                    Set(b.L1, 2 * nameValue.Value.Item1 - l2Value.Value.Item1, 2 * nameValue.Value.Item2 - l2Value.Value.Item2);
                }
                else
                {
                    HandleIdentical(b.L1);
                }
            }
            else if (l2Value is null)
            {
                if (nameValue is not null && l1Value is not null)
                {
                    Set(b.L2, 2 * nameValue.Value.Item1 - l1Value.Value.Item1, 2 * nameValue.Value.Item2 - l1Value.Value.Item2);
                }
                else
                {
                    HandleIdentical(b.L2);
                }
            }
        }

        void HandleIdentical(string location)
        {
            if (identicalLocations.TryGetValue(location, out var locs))
            {
                foreach (var loc in locs)
                {
                    if (coordinates.TryGetValue(loc.L, out var xy))
                    {
                        Set(location, xy.Item1 - loc.X, xy.Item2 - loc.Y);
                        break;
                    }
                }
            }
        }

        void Set(string name, long x, long y)
        {
            coordinates[name] = (x, y);
            changed = true;
        }
    }

    private record class At(string Name, long X, long Y);
    private record class From(string Name, long X, long Y, string L);
    private record class Between(string Name, string L1, string L2);
    private union Location(At, From, Between);
}