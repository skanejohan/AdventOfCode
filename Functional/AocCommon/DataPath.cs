namespace AocCommon;

public static class DataPath
{
    public static string DataPathTemplate { get; set; } = "";

    public static string GetDataPath(int year, int day)
    {
        return DataPathTemplate.Replace("{Year}", year.ToString()).Replace("{Day}", day.ToString("D2"));
    }
}

