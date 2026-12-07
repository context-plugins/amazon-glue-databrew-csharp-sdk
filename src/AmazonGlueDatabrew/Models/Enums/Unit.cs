using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// Unit of threshold value. Can be either a COUNT or PERCENTAGE of the full sample size used for validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Count = new("COUNT");

    public static readonly Unit Percentage = new("PERCENTAGE");

    public TResult Match<TResult>(Func<TResult> onCount, Func<TResult> onPercentage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Count => onCount(),
            _ when this == Percentage => onPercentage(),
            _ => otherwise(Value)
        };

    public void Match(Action onCount, Action onPercentage, Action<string> otherwise)
    {
        if (this == Count) onCount();
        else if (this == Percentage) onPercentage();
        else otherwise(Value);
    }
}
