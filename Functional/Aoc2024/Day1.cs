namespace Aoc2024;

using LineResult = Result<(long Fst, long Snd)>;
using DataResult = Result<(List<long> FstRow, List<long> SndRow)>;

internal static class Day1
{
    internal static Result<long> Part1() => GetData().Bind(SolvePart1);

    internal static Result<long> SolvePart1((List<long> FstRow, List<long> SndRow) data)
    {
        var fst = Ordered(data.FstRow);
        var snd = Ordered(data.SndRow);
        var dif = Zip(fst, snd, Diff);
        return Result<long>.Ok(Sum(dif));
    }

    internal static DataResult GetData()
    {
        return DataReader.ReadData(Utils.GetDataPath(2024, 1), ProjectLine, ProjectResult);

        static LineResult ProjectLine(string line)
        {
            var values = line.Split("   ").Select(long.Parse).ToList();
            return LineResult.Ok((values[0], values[1]));
        }

        static DataResult ProjectResult(IEnumerable<(long Fst, long Snd)> lines)
        {
            var fstRow = lines.Select(r => r.Fst).ToList();
            var sndRow = lines.Select(r => r.Snd).ToList();
            return DataResult.Ok((fstRow, sndRow));
        }
    }
}
