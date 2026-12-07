using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// Mode of data quality validation. Default mode is “CHECK_ALL” which verifies all rules defined in the selected ruleset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValidationMode>))]
public sealed class ValidationMode : OpenStringEnum<ValidationMode>
{
    private ValidationMode(string value) : base(value)
    {
    }

    public static readonly ValidationMode CheckAll = new("CHECK_ALL");

    public TResult Match<TResult>(Func<TResult> onCheckAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CheckAll => onCheckAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onCheckAll, Action<string> otherwise)
    {
        if (this == CheckAll) onCheckAll();
        else otherwise(Value);
    }
}
