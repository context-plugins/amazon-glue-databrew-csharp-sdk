using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record Sample
{
    /// <summary>
    /// The number of rows in the sample.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Size")]
    public int? Size { get; init; }

    /// <summary>
    /// The way in which DataBrew obtains rows from a dataset.
    /// </summary>
    [JsonPropertyName("Type")]
    public required TypeAwsGlueDataBrewProjectsApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
