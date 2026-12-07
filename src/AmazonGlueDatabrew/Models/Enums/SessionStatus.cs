using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// Describes the current state of the session: PROVISIONING - allocating resources for the session. INITIALIZING - getting the session ready for first use. ASSIGNED - the session is ready for use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SessionStatus>))]
public sealed class SessionStatus : OpenStringEnum<SessionStatus>
{
    private SessionStatus(string value) : base(value)
    {
    }

    public static readonly SessionStatus Assigned = new("ASSIGNED");

    public static readonly SessionStatus Failed = new("FAILED");

    public static readonly SessionStatus Initializing = new("INITIALIZING");

    public static readonly SessionStatus Provisioning = new("PROVISIONING");

    public static readonly SessionStatus Ready = new("READY");

    public static readonly SessionStatus Recycling = new("RECYCLING");

    public static readonly SessionStatus Rotating = new("ROTATING");

    public static readonly SessionStatus Terminated = new("TERMINATED");

    public static readonly SessionStatus Terminating = new("TERMINATING");

    public static readonly SessionStatus Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onAssigned,
        Func<TResult> onFailed,
        Func<TResult> onInitializing,
        Func<TResult> onProvisioning,
        Func<TResult> onReady,
        Func<TResult> onRecycling,
        Func<TResult> onRotating,
        Func<TResult> onTerminated,
        Func<TResult> onTerminating,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assigned => onAssigned(),
            _ when this == Failed => onFailed(),
            _ when this == Initializing => onInitializing(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Ready => onReady(),
            _ when this == Recycling => onRecycling(),
            _ when this == Rotating => onRotating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Terminating => onTerminating(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssigned,
        Action onFailed,
        Action onInitializing,
        Action onProvisioning,
        Action onReady,
        Action onRecycling,
        Action onRotating,
        Action onTerminated,
        Action onTerminating,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == Assigned) onAssigned();
        else if (this == Failed) onFailed();
        else if (this == Initializing) onInitializing();
        else if (this == Provisioning) onProvisioning();
        else if (this == Ready) onReady();
        else if (this == Recycling) onRecycling();
        else if (this == Rotating) onRotating();
        else if (this == Terminated) onTerminated();
        else if (this == Terminating) onTerminating();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
