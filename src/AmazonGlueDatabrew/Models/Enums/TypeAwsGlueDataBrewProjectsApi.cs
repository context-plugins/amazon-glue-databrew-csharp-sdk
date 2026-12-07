using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The way in which DataBrew obtains rows from a dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsGlueDataBrewProjectsApi>))]
public sealed class TypeAwsGlueDataBrewProjectsApi : OpenStringEnum<TypeAwsGlueDataBrewProjectsApi>
{
    private TypeAwsGlueDataBrewProjectsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsGlueDataBrewProjectsApi FirstN = new("FIRST_N");

    public static readonly TypeAwsGlueDataBrewProjectsApi LastN = new("LAST_N");

    public static readonly TypeAwsGlueDataBrewProjectsApi Random = new("RANDOM");

    public TResult Match<TResult>(Func<TResult> onFirstN,
        Func<TResult> onLastN,
        Func<TResult> onRandom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FirstN => onFirstN(),
            _ when this == LastN => onLastN(),
            _ when this == Random => onRandom(),
            _ => otherwise(Value)
        };

    public void Match(Action onFirstN, Action onLastN, Action onRandom, Action<string> otherwise)
    {
        if (this == FirstN) onFirstN();
        else if (this == LastN) onLastN();
        else if (this == Random) onRandom();
        else otherwise(Value);
    }
}
