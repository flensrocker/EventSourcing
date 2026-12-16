using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace Flensrocker.EventSourcing.Abstractions;

[GenerateSerializer]
[Alias($"{EventSourcingConstants.DomainResult.Base}`1")]
public abstract class DomainResult<T>
{
  private DomainResult() { }

  public abstract DomainResult<TOut> Cast<TOut>();

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.BadRequest}`1")]
  public sealed class BadRequest : DomainResult<T>
  {
    [Id(0)]
    public string? Message { get; init; }

    public override DomainResult<TOut> Cast<TOut>()
    {
      return new DomainResult<TOut>.BadRequest { Message = Message };
    }
  }

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.Forbid}`1")]
  public sealed class Forbid : DomainResult<T>
  {
    public override DomainResult<TOut> Cast<TOut>()
    {
      return new DomainResult<TOut>.Forbid();
    }
  }

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.InternalError}`1")]
  public sealed class InternalError : DomainResult<T>
  {
    [Id(0)]
    public string? Message { get; init; }

    public override DomainResult<TOut> Cast<TOut>()
    {
      return new DomainResult<TOut>.InternalError { Message = Message };
    }
  }

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.NotFound}`1")]
  public sealed class NotFound : DomainResult<T>
  {
    [Id(0)]
    public string? Message { get; init; }

    public override DomainResult<TOut> Cast<TOut>()
    {
      return new DomainResult<TOut>.NotFound { Message = Message };
    }
  }

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.Success}`1")]
  public sealed class Success : DomainResult<T>
  {
    [Id(0)]
    public required T Value { get; init; }

    public override DomainResult<TOut> Cast<TOut>()
    {
      return Value is TOut outValue
        ? new DomainResult<TOut>.Success { Value = outValue }
        : new DomainResult<TOut>.Success { Value = default! };
    }
  }

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.Unauthorized}`1")]
  public sealed class Unauthorized : DomainResult<T>
  {
    public override DomainResult<TOut> Cast<TOut>()
    {
      return new DomainResult<TOut>.Unauthorized();
    }
  }

  [GenerateSerializer]
  [Alias($"{EventSourcingConstants.DomainResult.ValidationProblem}`1")]
  public sealed class ValidationProblem : DomainResult<T>
  {
    [Id(0)]
    public required string Title { get; init; }

    [Id(1)]
    public required string Detail { get; init; }

    [Id(2)]
    public required ImmutableDictionary<string, string[]> Errors { get; init; }

    public override DomainResult<TOut> Cast<TOut>()
    {
      return new DomainResult<TOut>.ValidationProblem
      {
        Title = Title,
        Detail = Detail,
        Errors = Errors,
      };
    }
  }

  public static implicit operator DomainResult<T>(T value) => new Success { Value = value };

  public static implicit operator DomainResult<T>(DomainResult.BadRequest error) => new BadRequest { Message = error.Message };

  public static implicit operator DomainResult<T>(DomainResult.Forbid error) => new Forbid();

  public static implicit operator DomainResult<T>(DomainResult.InternalError error) => new InternalError { Message = error.Message };

  public static implicit operator DomainResult<T>(DomainResult.NotFound error) => new NotFound { Message = error.Message };

  public static implicit operator DomainResult<T>(DomainResult.Unauthorized error) => new Unauthorized();

  public static implicit operator DomainResult<T>(DomainResult.ValidationProblem error) =>
    new ValidationProblem
    {
      Title = error.Title,
      Detail = error.Detail,
      Errors = error.Errors,
    };

  public static implicit operator Task<DomainResult<T>>(DomainResult<T> result) => Task.FromResult(result);
}

public static class DomainResult
{
  public readonly struct BadRequest(string? message)
  {
    public string? Message { get; init; } = message;
  }

  public struct Forbid { }

  public readonly struct InternalError(string? message)
  {
    public string? Message { get; init; } = message;
  }

  public readonly struct NotFound(string? message)
  {
    public string? Message { get; init; } = message;
  }

  public static DomainResult<T> Success<T>(T value) => new DomainResult<T>.Success { Value = value };

  public static readonly DomainResult<object?> Ok = new DomainResult<object?>.Success { Value = null };

  public readonly struct Unauthorized { }

  // TODO make a ValidationProblemBuilder which return success if no errors
  public struct ValidationProblem
  {
    public string Title { get; init; } = "";

    public string Detail { get; init; } = "";

    public ImmutableDictionary<string, string[]> Errors { get; private set; } = ImmutableDictionary<string, string[]>.Empty;

    public readonly bool HasErrors
    {
      get => Errors.Count > 0;
    }

    public ValidationProblem() { }

    public ValidationProblem(string title, string detail, string errorKey, string errorMessage)
    {
      Title = title;
      Detail = detail;
      AddError(errorKey, errorMessage);
    }

    public ValidationProblem AddError(string key, string[] messages)
    {
      if (Errors.TryGetValue(key, out var existingMessages))
        Errors = Errors.SetItem(key, existingMessages.Concat(messages).ToArray());
      else
        Errors = Errors.Add(key, messages);

      return this;
    }

    public ValidationProblem AddError(string key, string message) => AddError(key, [message]);
  }
}

public static class DomainResultExtensions
{
  extension<T>(DomainResult<T> result)
  {
    public bool IsSuccess()
    {
      return result is DomainResult<T>.Success;
    }

    public bool IsSuccess([MaybeNullWhen(false)] out T value)
    {
      if (result is DomainResult<T>.Success success)
      {
        value = success.Value;
        return true;
      }

      value = default!;
      return false;
    }

    public DomainResult<TOut> Pipe<TOut>(Func<T, DomainResult<TOut>> onSuccess)
    {
      return result.IsSuccess(out var value) ? onSuccess(value) : result.Cast<TOut>();
    }

    public async Task<DomainResult<TOut>> Pipe<TOut>(
      Func<T, CancellationToken, Task<DomainResult<TOut>>> onSuccessAsync,
      CancellationToken cancellationToken
    )
    {
      return result.IsSuccess(out var value) ? await onSuccessAsync(value, cancellationToken).ConfigureAwait(false) : result.Cast<TOut>();
    }

    public async Task<DomainResult<TOut>> Pipe<TOut>(Func<T, Task<DomainResult<TOut>>> onSuccessAsync)
    {
      return result.IsSuccess(out var value) ? await onSuccessAsync(value).ConfigureAwait(false) : result.Cast<TOut>();
    }

    public async Task<DomainResult<TOut>> Pipe<TOut>(Func<T, Task<DomainResult<TOut>>> onSuccessAsync, Func<Task> onErrorAsync)
    {
      if (result.IsSuccess(out var value))
        return await onSuccessAsync(value).ConfigureAwait(false);

      await onErrorAsync().ConfigureAwait(false);
      return result.Cast<TOut>();
    }
  }

  extension<T>(Task<DomainResult<T>> asyncResult)
  {
    public async Task<DomainResult<TOut>> Pipe<TOut>(Func<T, DomainResult<TOut>> onSuccess)
    {
      var result = await asyncResult.ConfigureAwait(false);
      return result.Pipe(onSuccess);
    }

    public async Task<DomainResult<TOut>> Pipe<TOut>(
      Func<T, CancellationToken, Task<DomainResult<TOut>>> onSuccessAsync,
      CancellationToken cancellationToken
    )
    {
      var result = await asyncResult.ConfigureAwait(false);
      return await result.Pipe(onSuccessAsync, cancellationToken).ConfigureAwait(false);
    }

    public async Task<DomainResult<TOut>> Pipe<TOut>(Func<T, Task<DomainResult<TOut>>> onSuccessAsync)
    {
      var result = await asyncResult.ConfigureAwait(false);
      return await result.Pipe(onSuccessAsync).ConfigureAwait(false);
    }

    public async Task<DomainResult<TOut>> Pipe<TOut>(Func<T, Task<DomainResult<TOut>>> onSuccessAsync, Func<Task> onErrorAsync)
    {
      var result = await asyncResult.ConfigureAwait(false);
      return await result.Pipe(onSuccessAsync, onErrorAsync).ConfigureAwait(false);
    }
  }

  public static DomainResult<object?> TryCatch(Action operation)
  {
    try
    {
      operation();
      return DomainResult.Ok;
    }
    catch (Exception ex)
    {
      return new DomainResult<object?>.InternalError { Message = ex.Message };
    }
  }

  public static async Task<DomainResult<object?>> TryCatch(Func<Task> operation)
  {
    try
    {
      await operation().ConfigureAwait(false);
      return DomainResult.Ok;
    }
    catch (Exception ex)
    {
      return new DomainResult<object?>.InternalError { Message = ex.Message };
    }
  }

  public static DomainResult<T> TryCatch<T>(Func<T> operation)
  {
    try
    {
      return operation();
    }
    catch (Exception ex)
    {
      return new DomainResult<T>.InternalError { Message = ex.Message };
    }
  }

  public static async Task<DomainResult<T>> TryCatch<T>(Func<Task<T>> operation)
  {
    try
    {
      return await operation().ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      return new DomainResult<T>.InternalError { Message = ex.Message };
    }
  }
}
