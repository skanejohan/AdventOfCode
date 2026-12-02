using AdventOfCode.Common;
using System;

namespace AdventOfCode;

public static class Runner2026
{
    public static void TestAll()
    {
        try
        {
            Console.WriteLine("Running tests for 2026");
            Verifier.Verify(76923790, Y2026.Day01.Solver.Part1(), "day 01 part 1");
            Verifier.Verify(117046800, Y2026.Day01.Solver.Part2(), "day 01 part 2");
            Verifier.Verify(3958, Y2026.Day02.Solver.Part1(), "day 02 part 1");
            Verifier.Verify(6511, Y2026.Day02.Solver.Part2(), "day 02 part 2");
            //Verifier.Verify(17100, Y2026.Day03.Solver.Part1(), "day 03 part 1");
            //Verifier.Verify(170418192256861, Y2026.Day03.Solver.Part2(), "day 03 part 2");
            //Verifier.Verify(1523, Y2026.Day04.Solver.Part1(), "day 04 part 1");
            //Verifier.Verify(9290, Y2026.Day04.Solver.Part2(), "day 04 part 2");
            //Verifier.Verify(739, Y2026.Day05.Solver.Part1(), "day 05 part 1");
            //Verifier.Verify(344486348901788, Y2026.Day05.Solver.Part2(), "day 05 part 2");
            //Verifier.Verify(4405895212738, Y2026.Day06.Solver.Part1(), "day 06 part 1");
            //Verifier.Verify(7450962489289, Y2026.Day06.Solver.Part2(), "day 06 part 2");
            //Verifier.Verify(1717, Y2026.Day07.Solver.Part1(), "day 07 part 1");
            //Verifier.Verify(231507396180012, Y2026.Day07.Solver.Part2(), "day 07 part 2");
            //Verifier.Verify(66912, Y2026.Day08.Solver.Part1(), "day 08 part 1");
            //Verifier.Verify(724454082, Y2026.Day08.Solver.Part2(), "day 08 part 2");
            //Verifier.Verify(4777816465, Y2026.Day09.Solver.Part1(), "day 09 part 1");
            //Verifier.Verify(1410501884, Y2026.Day09.Solver.Part2(), "day 09 part 2");
            //Verifier.Verify(417, Y2026.Day10.Solver.Part1(), "day 10 part 1");
            //Verifier.Verify(0, Y2026.Day10.Solver.Part2(), "day 10 part 2");
            //Verifier.Verify(724, Y2026.Day11.Solver.Part1(), "day 11 part 1");
            //Verifier.Verify(0, Y2026.Day11.Solver.Part2(), "day 11 part 2");
            //Verifier.Verify(0, Y2026.Day12.Solver.Part1(), "day 12 part 1");
            //Verifier.Verify(0, Y2026.Day12.Solver.Part2(), "day 12 part 2");
            Console.WriteLine("All tests for 2026 OK");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
