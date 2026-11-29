namespace Aoc2024;

internal static class Utils
{
    internal static string DataPathTemplate { get; set; } = "";

    internal static string GetDataPath(int year, int day)
    {
        return DataPathTemplate.Replace("{Year}", year.ToString()).Replace("{Day}", day.ToString("D2"));
    }
}

internal static class DataReader
{
    public static IEnumerable<Result<T>> ReadData<T>(string filePath, Func<string, Result<T>> lineProjector)
    {
        return CreateFile(filePath).ReadLines().Select(line => line.BindSafe(lineProjector));
    }

    public static Result<T> ReadData<T, TL>(string filePath, Func<string, Result<TL>> lineProjector, Func<IEnumerable<TL>, Result<T>> resultProjector)
    {
        var lines = ReadData(filePath, lineProjector);
        return lines.All(r => r.IsSuccess)
            ? resultProjector(lines.Select(r => r.Value!))
            : Result<T>.Fail(lines.First(r => !r.IsSuccess).Error!);
    }
}
