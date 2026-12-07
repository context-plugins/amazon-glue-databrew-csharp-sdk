using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// Enables or disables Amazon CloudWatch logging for the job. If logging is enabled, CloudWatch writes one log stream for each job run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogSubscriptionAwsGlueDataBrewProfileJobsApi>))]
public sealed class LogSubscriptionAwsGlueDataBrewProfileJobsApi : OpenStringEnum<LogSubscriptionAwsGlueDataBrewProfileJobsApi>
{
    private LogSubscriptionAwsGlueDataBrewProfileJobsApi(string value) : base(value)
    {
    }

    public static readonly LogSubscriptionAwsGlueDataBrewProfileJobsApi Enable = new("ENABLE");

    public static readonly LogSubscriptionAwsGlueDataBrewProfileJobsApi Disable = new("DISABLE");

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
