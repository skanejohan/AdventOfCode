namespace Y2026.Day08;

public static class Solver
{
    
    public static string Part1()
    {
        return Solve("mjncshkq", 1405, 16);
    }

    public static long Part2()
    {
        return 0;
    }

    private static string Solve(string seed, int start, int length)
    {
        var result = seed;
        var n = 1;
        while(result.Length < start + length)
        {
            var extracted = new string(result.Substring(n-1, n).Reverse().ToArray());
            result += extracted;
            n++;
        }
        return result.Substring(start-1, length);
    }
}

