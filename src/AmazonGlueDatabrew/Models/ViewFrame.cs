using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record ViewFrame
{
    /// <summary>
    /// The starting index for the range of columns to return in the view frame.
    /// </summary>
    [JsonPropertyName("StartColumnIndex")]
    public required int StartColumnIndex { get; init; }

    /// <summary>
    /// The number of columns to include in the view frame, beginning with the StartColumnIndex value and ignoring any columns in the HiddenColumns list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColumnRange")]
    public int? ColumnRange { get; init; }

    /// <summary>
    /// A list of columns to hide in the view frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HiddenColumns")]
    public IReadOnlyList<string>? HiddenColumns { get; init; }

    /// <summary>
    /// The starting index for the range of rows to return in the view frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartRowIndex")]
    public int? StartRowIndex { get; init; }

    /// <summary>
    /// The number of rows to include in the view frame, beginning with the StartRowIndex value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RowRange")]
    public int? RowRange { get; init; }

    /// <summary>
    /// Controls if analytics computation is enabled or disabled. Enabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Analytics")]
    public Analytics? Analytics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ViewFrame? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartColumnIndex.ValueEquals(other.StartColumnIndex)
            && ColumnRange.ValueEquals(other.ColumnRange)
            && HiddenColumns.ValueEquals(other.HiddenColumns)
            && StartRowIndex.ValueEquals(other.StartRowIndex)
            && RowRange.ValueEquals(other.RowRange)
            && Analytics.ValueEquals(other.Analytics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartColumnIndex);
        hash.AddValue(ColumnRange);
        hash.AddValue(HiddenColumns);
        hash.AddValue(StartRowIndex);
        hash.AddValue(RowRange);
        hash.AddValue(Analytics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
