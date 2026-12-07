using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record ProfileConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetStatisticsConfiguration")]
    public StatisticsConfiguration? DatasetStatisticsConfiguration { get; init; }

    /// <summary>
    /// List of column selectors. ProfileColumns can be used to select columns from the dataset. When ProfileColumns is undefined, the profile job will profile all supported columns.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileColumns")]
    public IReadOnlyList<ColumnSelector>? ProfileColumns { get; init; }

    /// <summary>
    /// List of configurations for column evaluations. ColumnStatisticsConfigurations are used to select evaluations and override parameters of evaluations for particular columns. When ColumnStatisticsConfigurations is undefined, the profile job will profile all supported columns and run all supported evaluations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColumnStatisticsConfigurations")]
    public IReadOnlyList<ColumnStatisticsConfiguration>? ColumnStatisticsConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityDetectorConfiguration")]
    public EntityDetectorConfiguration? EntityDetectorConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetStatisticsConfiguration.ValueEquals(other.DatasetStatisticsConfiguration)
            && ProfileColumns.ValueEquals(other.ProfileColumns)
            && ColumnStatisticsConfigurations.ValueEquals(other.ColumnStatisticsConfigurations)
            && EntityDetectorConfiguration.ValueEquals(other.EntityDetectorConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetStatisticsConfiguration);
        hash.AddValue(ProfileColumns);
        hash.AddValue(ColumnStatisticsConfigurations);
        hash.AddValue(EntityDetectorConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
