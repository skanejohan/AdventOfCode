namespace AocLib.AocCollections;

public static class List
{
    public static List<T> Ordered<T>(IEnumerable<T> list)
    {
        var sorted = new List<T>(list);
        sorted.Sort();
        return sorted;
    }

    public static IEnumerable<T3> Zip<T1, T2, T3>(IEnumerable<T1> i1, IEnumerable<T2> i2, Func<T1, T2, T3> f)
    {
        using IEnumerator<T1> e1 = i1.GetEnumerator();
        using IEnumerator<T2> e2 = i2.GetEnumerator();
        while (e1.MoveNext() && e2.MoveNext())
        {
            yield return f(e1.Current, e2.Current);
        }
    }

    public static long Sum(IEnumerable<long> list)
    {
        return list.Sum();
    }

    public static long Product(IEnumerable<long> list)
    {
        return list.Aggregate(1L, (acc, x) => acc * x);
    }
}
