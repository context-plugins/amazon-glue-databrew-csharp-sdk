using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record DatabaseInputDefinition
{
    /// <summary>
    /// The Glue Connection that stores the connection information for the target database.
    /// </summary>
    [JsonPropertyName("GlueConnectionName")]
    public required string GlueConnectionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The table within the target database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseTableName")]
    public string? DatabaseTableName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TempDirectory")]
    public S3Location? TempDirectory { get; init; }

    /// <summary>
    /// Custom SQL to run against the provided Glue connection. This SQL will be used as the input for DataBrew projects and jobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryString")]
    public string? QueryString { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
