using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record StatisticsConfiguration
{
    /// <summary>
    /// List of included evaluations. When the list is undefined, all supported evaluations will be included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludedStatistics")]
    public IReadOnlyList<string>? IncludedStatistics { get; init; }

    /// <summary>
    /// List of overrides for evaluations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Overrides")]
    public IReadOnlyList<StatisticOverride>? Overrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StatisticsConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncludedStatistics.ValueEquals(other.IncludedStatistics)
            && Overrides.ValueEquals(other.Overrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncludedStatistics);
        hash.AddValue(Overrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
