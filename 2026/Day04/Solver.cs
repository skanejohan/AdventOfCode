using CSharpLib;

namespace Y2026.Day04;

public static class Solver
{
    public static long Part1()
    {
        var data = new DataLoader(2026, 4).ReadStrings("Data.txt");
        return data.Select(Solve).Sum();
    }

    public static long Part2()
    {
        var data = new DataLoader(2026, 4).ReadStrings("Data.txt");
        var s = string.Join("", data);
        return Solve(s);
    }

    private static int Solve(string barcode)
    {
        List<(char, int)> barcodeChars = [.. barcode.Select((c, i) => (c, i)).Where(ci=> ci.c != '?')]; // Generate list of (char, int) for all non-? characters in the barcode
        for (var i = 1; i <= barcode.Length; i++)
        {
            if (CanBuildInstructionsOfLength(i, barcodeChars))
            {
                return i;
            }
        }
        return 0; // Should not happen
    }

    private static bool CanBuildInstructionsOfLength(int length, List<(char, int)> barcodeChars)
    {
        var usedChars = new Dictionary<int, char>();
        foreach (var (c, i) in barcodeChars)
        {
            var index = i % length;
            if (usedChars.TryGetValue(index, out var existingChar))
            {
                if (existingChar != c)
                {
                    return false;
                }
            }
            else
            {
                usedChars[index] = c;
            }
        }
        return true;
    }
}
