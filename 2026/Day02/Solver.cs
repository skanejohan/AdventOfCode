using CSharpLib;

namespace Y2026.Day02;

public static class Solver
{
    public static long Part1()
    {
        return Solve(LoadData("Data.txt"));
    }

    public static long Part2()
    {
        char current = 'r';
        var program1 = LoadData("Data.txt");
        List<char> program2 = [];
        while(true)
        {
            var i = FindIndexOfFarthestAway(current, program1);
            if (i == -1)
            {
                break;
            }
            program2.Add(program1[i]);
            program1.RemoveAt(i);
        }
        return Solve(program2);
    }

    private static int FindIndexOfFarthestAway(char current, List<char> program)
    {
        var currentValue = values[current];
        var farthestIndex = -1;
        var farthestDistance = -1;
        for (int i = 0; i < program.Count; i++)
        {
            var c = program[i];
            var diff = values[c] - currentValue;
            if (diff < 1)
            {
                diff += 6;
            }
            if (diff > farthestDistance)
            {
                farthestDistance = diff;
                farthestIndex = i;
            }
        }
        return farthestIndex;
    }

    public static long Solve(List<char> program)
    {
        char current = 'r';
        return program.Aggregate(
            seed: 0L,
            func: (acc, c) =>
            {
                long diff = values[c] - values[current];
                if (diff < 1)
                {
                    diff += 6;
                }
                current = c;
                return acc + diff;
            });
    }

    private static List<char> LoadData(string fileName) => [.. new DataLoader(2026, 2).ReadStrings(fileName).First()];

    private static readonly Dictionary<char, int> values = new() { ['r'] = 0, ['o'] = 1, ['y'] = 2, ['g'] = 3, ['b'] = 4, ['v'] = 5 };
}
