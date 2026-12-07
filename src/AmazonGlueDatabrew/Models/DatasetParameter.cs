using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record DatasetParameter
{
    /// <summary>
    /// The name of the parameter that is used in the dataset's Amazon S3 path.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the dataset parameter, can be one of a 'String', 'Number' or 'Datetime'.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatetimeOptions")]
    public DatetimeOptions? DatetimeOptions { get; init; }

    /// <summary>
    /// Optional boolean value that defines whether the captured value of this parameter should be used to create a new column in a dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateColumn")]
    public bool? CreateColumn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filter")]
    public FilterExpression? Filter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
