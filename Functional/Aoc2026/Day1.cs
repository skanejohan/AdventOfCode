namespace Aoc2026;

internal static class Day1
{
    internal static Result<long> Part1() => GetData().Bind(SolvePart1);
    internal static Result<long> Part2() => GetData().Bind(SolvePart2);

    internal static Result<long> SolvePart1(Dictionary<long, long> occurrences)
    {
        var threeHighest = occurrences.OrderBy(kvp => kvp.Value).Reverse().Take(3).Select(kvp => kvp.Key);
        return Result<long>.Ok(Product(threeHighest));
    }

    internal static Result<long> SolvePart2(Dictionary<long, long> occurrences)
    {
        var threeLowest = occurrences.OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key);
        return Result<long>.Ok(Product(threeLowest));
    }

    internal static Result<Dictionary<long, long>> GetData()
    {
        Dictionary<long, long> occurrences = [];
        var data = DataReader.ReadDataId(GetDataPath(2026, 1), line => Result<long>.Ok(long.Parse(line)));
        return data.Bind(
            data =>
            {
                foreach (var d in data)
                {
                    occurrences.TryGetValue(d, out var v);
                    occurrences[d] = v + 1;
                }
                return Result<Dictionary<long, long>>.Ok(occurrences);
            });
    }
}
