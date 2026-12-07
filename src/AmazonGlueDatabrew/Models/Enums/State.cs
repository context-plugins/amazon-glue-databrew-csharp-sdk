using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The current state of the job run entity itself.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Starting = new("STARTING");

    public static readonly State Running = new("RUNNING");

    public static readonly State Stopping = new("STOPPING");

    public static readonly State Stopped = new("STOPPED");

    public static readonly State Succeeded = new("SUCCEEDED");

    public static readonly State Failed = new("FAILED");

    public static readonly State Timeout = new("TIMEOUT");

    public TResult Match<TResult>(Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Timeout => onTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarting,
        Action onRunning,
        Action onStopping,
        Action onStopped,
        Action onSucceeded,
        Action onFailed,
        Action onTimeout,
        Action<string> otherwise)
    {
        if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Timeout) onTimeout();
        else otherwise(Value);
    }
}
