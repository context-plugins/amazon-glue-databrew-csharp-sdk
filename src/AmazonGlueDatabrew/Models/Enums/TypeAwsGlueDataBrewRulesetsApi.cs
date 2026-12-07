using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The type of a threshold. Used for comparison of an actual count of rows that satisfy the rule to the threshold value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsGlueDataBrewRulesetsApi>))]
public sealed class TypeAwsGlueDataBrewRulesetsApi : OpenStringEnum<TypeAwsGlueDataBrewRulesetsApi>
{
    private TypeAwsGlueDataBrewRulesetsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsGlueDataBrewRulesetsApi GreaterThanOrEqual = new("GREATER_THAN_OR_EQUAL");

    public static readonly TypeAwsGlueDataBrewRulesetsApi LessThanOrEqual = new("LESS_THAN_OR_EQUAL");

    public static readonly TypeAwsGlueDataBrewRulesetsApi GreaterThan = new("GREATER_THAN");

    public static readonly TypeAwsGlueDataBrewRulesetsApi LessThan = new("LESS_THAN");

    public TResult Match<TResult>(Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThan => onLessThan(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreaterThanOrEqual,
        Action onLessThanOrEqual,
        Action onGreaterThan,
        Action onLessThan,
        Action<string> otherwise)
    {
        if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThan) onLessThan();
        else otherwise(Value);
    }
}
