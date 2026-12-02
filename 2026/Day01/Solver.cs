using CSharpLib;

namespace Y2026.Day01;

public static class Solver
{
    public static long Part1() => LoadData().OrderBy(kvp => kvp.Value).Reverse().Take(3).Select(kvp => kvp.Key).Aggregate(1L, (acc, k) => acc * k);

    public static long Part2() => LoadData().OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key).Aggregate(1L, (acc, k) => acc * k);

    private static Dictionary<long, long> LoadData()
    {
        Dictionary<long, long> occurrences = [];
        new DataLoader(2026, 1).ReadLongs("Data.txt").ToList().ForEach(d =>
        {
            occurrences.TryGetValue(d, out var v);
            occurrences[d] = v + 1;
        });
        return occurrences; 
    }
}
