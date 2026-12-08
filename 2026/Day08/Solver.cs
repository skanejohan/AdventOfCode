namespace Y2026.Day08;

public static class Solver
{
    // 01 02 03 04 05 06 07 08 09 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30 31 32 33 34 35 36 37 38 39 40
    // A  B  C  D  E  a  c  b  e  d  c  c  a  e  d  e  b  c  a  e  c  d  e  b  c  a  a  c  c  d  e  b  c  d  e  a  c  c  d  e 
    //                01    02       03          04             05                06                   07
    //                   03    05 04    07 06 05    09 08 07 06    11 10 09 08 07    13 12 11 10 09 08

    // What character should be at 26?
    // 26 -> 06 => The same one as in 06
    // 06 -> 01 => The same one as in 01 => a

    // What character should be at 33?
    // 33 -> 07 => The same one as in 07
    // 07 not found - find the first higher one: 08-> 02 => the same one as in 02 + (08-07) => the same one as in 03 => c

    public static string Part1()
    {
        return Solve("mjncshkq", 1405, 16);
    }

    public static string Part2()
    {
        return Solve("mjncshkq", 100000000001405, 16);
    }

    private static string Solve(string seed, long passwordStart, long passwordLength)
    {
        var result = new Char[passwordLength];

        Dictionary<long, char> cache = [];

        var fixPoints = GetFixPoints(seed.Length, passwordStart).ToList();

        for (var i = 0; i < passwordLength; i++)
        {
            result[i] = GetChar(passwordStart + i);
        }

        return new string(result);

        char GetChar(long index)
        {
            if (cache.TryGetValue(index, out char result))
            {
                return result;
            }

            if (index - 1 < seed.Length)
            {
                result = seed[(int)index - 1];
                cache[index] = result;
                return result;
            }

            var fixPoint = fixPoints.Find(p => p.From >= index);

            return fixPoint.From == index
                ? GetChar(fixPoint.To)
                : GetChar(fixPoint.To + (fixPoint.From - index));
        }

        IEnumerable<FixPoint> GetFixPoints(int offset, long max)
        {
            long n = 1;
            long p = offset;
            while (p < max)
            {
                p += n;
                yield return new(p, n);
                n++;
            }
            p += n;
            yield return new(p, n);
        }
    }

    record FixPoint(long From, long To);
}
