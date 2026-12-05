namespace Y2026.Day05;

public static class Solver
{
    
    public static long Part1()
    {
        HashSet<string> results = [];
        foreach(var result in Push1("0", inputFunctions, 2))
        {
            results.Add(result);
        }
        return results.Select(int.Parse).Sum();
    }

    public static long Part2()
    {
        HashSet<int> results = [0];
        Push2("0", inputFunctions, results);
        return results.Sum();
    }

    private static IEnumerable<string> Push1(string v, Func<string, string>[] functions, int remaining)
    {
        foreach(var fn in functions)
        {
            yield return fn(v);
            if (remaining > 0)
            {
                foreach (var result in Push1(fn(v), functions, remaining - 1))
                {
                    yield return result;
                }
            }
        }
    }

    private static void Push2(string v, Func<string, string>[] functions, HashSet<int> results)
    {
        foreach (var fn in functions)
        {
            var v2 = fn(v);
            var i2 = int.Parse(v2);
            if (i2 > 9999)
            {
                continue;
            }
            if (results.Add(i2))
            {
                Push2(v2, functions, results);
            }
        }
    }

    private static Func<string, string>[] testInputFunctions = // [9] [*9] [/2] [1->9] [oct] [bksp]
    [
        v => v == "0" ? "9" : v + "9", // [9]
        v => $"{int.Parse(v) * 9}", // [*9]
        v => $"{Math.Floor(double.Parse(v) / 2)}", // [/2]
        v => v.Replace("1", "9"), // [1->9]
        v => Convert.ToString(int.Parse(v), 8), // [oct]
        v => v.Length > 1 ? v[..^1] : "0", // [bksp]
    ];

    private static Func<string, string>[] inputFunctions = // [1->9] [0->7] [bksp] [*6] [*9] [9] [2] [oct] [/3]
    [
        v => v.Replace("1", "9"), // [1->9]
        v => v.Replace("0", "7"), // [0->7]
        v => v.Length > 1 ? v[..^1] : "0", // [bksp]
        v => $"{int.Parse(v) * 6}", // [*6]
        v => $"{int.Parse(v) * 9}", // [*9]
        v => v == "0" ? "9" : v + "9", // [9]
        v => v == "0" ? "2" : v + "2", // [2]
        v => Convert.ToString(int.Parse(v), 8), // [oct]
        v => $"{Math.Floor(double.Parse(v) / 3)}" // [/3]
    ];
}

