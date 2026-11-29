using AocLib.AocUtil;

namespace AocCommon;

public static class AssertImpl
{
    public static void Run<T>(int day, int part, Result<T> result, T expected) where T : IComparable<T>
    {
        var assertion = Assert(result, x => x.CompareTo(expected) == 0);
        assertion.Match(
            ok => Console.ForegroundColor = ConsoleColor.Green,
            fail => Console.ForegroundColor = ConsoleColor.Red
        );
        Console.WriteLine($"Day {day:D2}, part {part:D2}: " + assertion);
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    private static Result<T> Assert<T>(Result<T> result, Func<T, bool> assertFn)
    {
        return result.BindSafe(DoAssert);

        Result<T> DoAssert(T data)
        {
            return assertFn(data) ? Result<T>.Ok(data) : Result<T>.Fail(data?.ToString() ?? "");
        }
    }
}
