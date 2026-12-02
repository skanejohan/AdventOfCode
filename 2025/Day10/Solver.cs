using CSharpLib;
using CSharpLib.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Y2025.Day10;

public static class Solver
{
    public static long Part1()
    {
        var data = LoadData("Data.txt").ToList();
        return data.Select(d => GetAllIndicatorLightsAndMinPressesNeededToReachThem(d.Buttons)[d.IndicatorLights]).Sum();
    }

    public static long Part2()
    {
        return 0;
    }

    private static Dictionary<int, int> GetAllIndicatorLightsAndMinPressesNeededToReachThem(List<int> buttons)
    {
        List<List<int>> allCombinations = [];

        // Create a list of lists, where each list contains a combination of buttons. Each button
        // can be pressed or not pressed, so we need to generate all combinations of buttons.
        foreach (var btn in buttons)
        {
            var newCombinations = allCombinations.Select(c => c.Append(btn).ToList()).ToList();
            allCombinations.AddRange(newCombinations);
            allCombinations.Add([btn]);
        }

        // Now create a dictionary to hold the unique states and the fewest number of presses to reach
        // that state. The key is the state, and the value is the number of presses.
        Dictionary<int, int> results = []; // State, no of presses
        foreach(var combination in allCombinations)
        {
            var state = combination.Aggregate(0, (acc, btn) => acc ^ btn);
            if (results.TryGetValue(state, out var existingPresses))
            {
                results[state] = Math.Min(existingPresses, combination.Count);
            }
            else
            {
                results[state] = combination.Count;
            }
        };

        return results;
    }

    private static IEnumerable<Machine> LoadData(string fileName)
    {
        var lines = new DataLoader(2025, 10).ReadStrings(fileName);
        foreach (var line in lines)
        {
            yield return Parse(line);
        }
    }

    private static Machine Parse(string s)
    {
        var parts = s.Split(' ');
        var indicatorLightsDiagram = parts[0][1..^1].Reverse().FromBits('#');
        var buttons = parts[1..^1].Select(p => p[1..^1].Split(',').Select(int.Parse).FromBits()).ToList();
        var joltageLevels = parts.Last()[1..^1].Split(',').Select(int.Parse).ToList();
        return new Machine(indicatorLightsDiagram, buttons, joltageLevels);
    }

    private record Machine(int IndicatorLights, List<int> Buttons, List<int> JoltageLevels);
}
