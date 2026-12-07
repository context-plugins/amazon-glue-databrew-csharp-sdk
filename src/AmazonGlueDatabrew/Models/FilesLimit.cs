using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record FilesLimit
{
    /// <summary>
    /// The number of Amazon S3 files to select.
    /// </summary>
    [JsonPropertyName("MaxFiles")]
    public required int MaxFiles { get; init; }

    /// <summary>
    /// A criteria to use for Amazon S3 files sorting before their selection. By default uses LAST_MODIFIED_DATE as a sorting criteria. Currently it's the only allowed value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderedBy")]
    public OrderedBy? OrderedBy { get; init; }

    /// <summary>
    /// A criteria to use for Amazon S3 files sorting before their selection. By default uses DESCENDING order, i.e. most recent files are selected first. Another possible value is ASCENDING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Order")]
    public Order? Order { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
