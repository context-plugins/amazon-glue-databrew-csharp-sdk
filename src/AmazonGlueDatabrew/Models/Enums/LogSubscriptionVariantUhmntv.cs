using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The current status of Amazon CloudWatch logging for the job run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogSubscriptionVariantUhmntv>))]
public sealed class LogSubscriptionVariantUhmntv : OpenStringEnum<LogSubscriptionVariantUhmntv>
{
    private LogSubscriptionVariantUhmntv(string value) : base(value)
    {
    }

    public static readonly LogSubscriptionVariantUhmntv Enable = new("ENABLE");

    public static readonly LogSubscriptionVariantUhmntv Disable = new("DISABLE");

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
