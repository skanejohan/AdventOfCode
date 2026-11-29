namespace AocLib.AocCollections;

public static class List
{
    public static List<T> Ordered<T>(List<T> list)
    {
        var sorted = new List<T>(list);
        sorted.Sort();
        return sorted;
    }

    public static List<T3> Zip<T1, T2, T3>(List<T1> list1, List<T2> list2, Func<T1, T2, T3> f)
    {
        var result = new List<T3>();
        var minLength = Math.Min(list1.Count, list2.Count);
        for (int i = 0; i < minLength; i++)
        {
            result.Add(f(list1[i], list2[i]));
        }
        return result;
    }

    public static long Sum(List<long> list)
    {
        return list.Sum();
    }
}
