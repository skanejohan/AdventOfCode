namespace AocCommon;

public static class DataPath
{
    public static string DataPathTemplate { get; set; } = "";

    public static string GetDataPath(int year, int day, bool test = false)
    {
        var path = DataPathTemplate.Replace("{Year}", year.ToString()).Replace("{Day}", day.ToString("D2"));
        if (test)
        {
            path = path.Replace(".txt", "Test.txt");
        }
        return path;
    }
}

