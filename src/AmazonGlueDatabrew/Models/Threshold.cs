using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record Threshold
{
    /// <summary>
    /// The value of a threshold.
    /// </summary>
    [JsonPropertyName("Value")]
    public required double Value { get; init; }

    /// <summary>
    /// The type of a threshold. Used for comparison of an actual count of rows that satisfy the rule to the threshold value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsGlueDataBrewRulesetsApi? Type { get; init; }

    /// <summary>
    /// Unit of threshold value. Can be either a COUNT or PERCENTAGE of the full sample size used for validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unit")]
    public Unit? Unit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
