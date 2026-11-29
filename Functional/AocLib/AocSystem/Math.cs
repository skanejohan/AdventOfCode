namespace AocLib.AocSystem;

public static class Math
{
    public static long Abs(long x) => x < 0 ? -x : x;
    public static long Sub(long m, long n) => m - n;
    public static long Sub((long m, long n) pair) => pair.m - pair.n;
    public static long Diff(long m, long n) => Abs(Sub(m, n));
    public static long Diff((long m, long n) pair) => Abs(Sub(pair));
}
