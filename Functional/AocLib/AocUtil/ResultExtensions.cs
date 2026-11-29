namespace AocLib.AocUtil;

public static class ResultExtensions
{
    public static Result<TAccumulate> Foldl<TValue, TAccumulate>(this IEnumerable<Result<TValue>> results, Func<TValue, TAccumulate, TAccumulate> func, TAccumulate seed)
    {
        return Fold(results, func, seed, 0, i => i < results.Count(), i => i + 1);
    }

    public static Result<TAccumulate> Foldr<TValue, TAccumulate>(this IEnumerable<Result<TValue>> results, Func<TValue, TAccumulate, TAccumulate> func, TAccumulate seed)
    {
        return Fold(results, func, seed, results.Count() - 1, i => i >= 0, i => i - 1);
    }

    private static Result<TAccumulate> Fold<TValue, TAccumulate>(this IEnumerable<Result<TValue>> results, Func<TValue, TAccumulate, TAccumulate> func, TAccumulate seed,
        int startIndex, Func<int, bool> isOkIndex, Func<int, int> nextIndexFn)
    {
        var resultList = results.ToList();
        if (resultList.Any(r => !r.IsSuccess))
        {
            return Result<TAccumulate>.Fail(resultList.First(r => !r.IsSuccess).Error!);
        }
        TAccumulate acc = seed;
        for (int i = startIndex; isOkIndex(i); i = nextIndexFn(i))
        {
            acc = func(resultList[i].Value!, acc);
        }
        return Result<TAccumulate>.Ok(acc);
    }
}
