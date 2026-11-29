namespace AocLib.AocUtil;

public readonly record struct Result<TValue>(TValue? Value, string? Error, bool IsSuccess)
{
    public static Result<TValue> Ok(TValue value) => new(value, null, true);
    public static Result<TValue> Fail(string error) => new(default, error, false);

    public override string ToString()
    {
        return IsSuccess ? $"Ok({Value})" : $"Fail({Error})";
    }

    public Result<TOut> Bind<TOut>(Func<TValue, Result<TOut>> next) => IsSuccess ? next(Value!) : Result<TOut>.Fail(Error!);
    
    public Result<TOut> BindSafe<TOut>(Func<TValue, Result<TOut>> next)
    {
        if (IsSuccess)
        {
            try
            {
                return next(Value!);
            }
            catch (Exception ex)
            {
                return Result<TOut>.Fail(ex.Message);
            }
        }
        else
        {
            return Result<TOut>.Fail(Error!);
        }
    }

    public Result<TOut> Map<TOut>(Func<TValue, TOut> map) => IsSuccess ? Result<TOut>.Ok(map(Value!)) : Result<TOut>.Fail(Error!);

    public void Match(Action<TValue> onSuccess, Action<string> onFailure)
    {
        if (IsSuccess)
        {
            onSuccess(Value!);
        }
        else
        {
            onFailure(Error!);
        }
    }
}
