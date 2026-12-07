using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// Indicates whether Amazon CloudWatch logging is enabled for this job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogSubscription>))]
public sealed class LogSubscription : OpenStringEnum<LogSubscription>
{
    private LogSubscription(string value) : base(value)
    {
    }

    public static readonly LogSubscription Enable = new("ENABLE");

    public static readonly LogSubscription Disable = new("DISABLE");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
