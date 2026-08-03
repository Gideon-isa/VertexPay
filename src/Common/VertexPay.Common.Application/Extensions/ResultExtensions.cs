using VertexPay.Common.Domain;

namespace VertexPay.Common.Application.Extensions;

public static class ResultExtensions
{
    public static Result<TOut> Bind<TValue, TOut>(this Result<TValue> result, Func<TValue, Result<TOut>> next)
    {
        if (result.IsFailure)
        {
            return Result.Failure<TOut>(result.Error);
        }

        return next(result.Value);
    }

    public static Result Bind<TValue>(this Result<TValue> result, Func<TValue, Result> next)
    {
        return result.IsFailure? Result.Failure(result.Error) : next(result.Value);
    }

    public static Result<TOut> Map<TValue, TOut>(this Result<TValue> result, Func<TValue, TOut> map)
    {
        if (result.IsFailure)
        {
            return Result.Failure<TOut>(result.Error);
        }
        return Result.Success(map(result.Value));
    }


    // NEW — binds a SYNCHRONOUS Result<TValue> to an ASYNC continuation that
    // itself returns Task<Result<TOut>>. This is what lets you chain
    // .Bind(...) into an I/O call like InitializeSessionAsync.
    public static async Task<Result<TOut>> BindAsync<TValue, TOut>(
        this Result<TValue> result,
        Func<TValue, Task<Result<TOut>>> next)
    {
        if (result.IsFailure)
        {
            return Result.Failure<TOut>(result.Error);
        }

        return await next(result.Value);
    }

    // NEW — binds an ALREADY-ASYNC Result (Task<Result<TValue>>) to a further
    // async continuation. Needed for chaining MULTIPLE async steps together,
    // e.g. .BindAsync(...).BindAsync(...) — without this overload, the second
    // .BindAsync call would be operating on a Task, not a Result, and wouldn't
    // resolve to this extension method at all.
    public static async Task<Result<TOut>> BindAsync<TValue, TOut>(
        this Task<Result<TValue>> resultTask,
        Func<TValue, Task<Result<TOut>>> next)
    {
        Result<TValue> result = await resultTask;

        if (result.IsFailure)
        {
            return Result.Failure<TOut>(result.Error);
        }

        return await next(result.Value);
    }

    // NEW — same idea for Map, so you can also do a synchronous transform
    // AFTER an async step without manually awaiting and re-wrapping every time.
    public static async Task<Result<TOut>> MapAsync<TValue, TOut>(
        this Task<Result<TValue>> resultTask,
        Func<TValue, TOut> map)
    {
        Result<TValue> result = await resultTask;

        if (result.IsFailure)
        {
            return Result.Failure<TOut>(result.Error);
        }

        return Result.Success(map(result.Value));
    }


    public static Result<T> Tap<T>(
    this Result<T> result,
    Action<T> action)
    {
        if (result.IsSuccess)
        {
            action(result.Value);
        }

        return result;
    }


    public static async Task<Result<T>> TapAsync<T>(
    this Task<Result<T>> resultTask,
    Func<T, Task> action)
    {
        Result<T> result = await resultTask;

        if (result.IsSuccess)
        {
            await action(result.Value);
        }

        return result;
    }

}
