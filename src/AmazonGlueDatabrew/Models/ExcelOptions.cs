using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record ExcelOptions
{
    /// <summary>
    /// One or more named sheets in the Excel file that will be included in the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SheetNames")]
    public IReadOnlyList<string>? SheetNames { get; init; }

    /// <summary>
    /// One or more sheet numbers in the Excel file that will be included in the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SheetIndexes")]
    public IReadOnlyList<int>? SheetIndexes { get; init; }

    /// <summary>
    /// A variable that specifies whether the first row in the file is parsed as the header. If this value is false, column names are auto-generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeaderRow")]
    public bool? HeaderRow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExcelOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SheetNames.ValueEquals(other.SheetNames)
            && SheetIndexes.ValueEquals(other.SheetIndexes)
            && HeaderRow.ValueEquals(other.HeaderRow)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SheetNames);
        hash.AddValue(SheetIndexes);
        hash.AddValue(HeaderRow);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
