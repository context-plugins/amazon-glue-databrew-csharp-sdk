using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record FilterExpression
{
    /// <summary>
    /// The expression which includes condition names followed by substitution variables, possibly grouped and combined with other conditions. For example, "(starts_with :prefix1 or starts_with :prefix2) and (ends_with :suffix1 or ends_with :suffix2)". Substitution variables should start with ':' symbol.
    /// </summary>
    [JsonPropertyName("Expression")]
    public required string Expression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The map of substitution variable names to their values used in this filter expression.
    /// </summary>
    [JsonPropertyName("ValuesMap")]
    public required IReadOnlyDictionary<string, string> ValuesMap
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FilterExpression? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Expression.ValueEquals(other.Expression)
            && ValuesMap.ValueEquals(other.ValuesMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Expression);
        hash.AddValue(ValuesMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
