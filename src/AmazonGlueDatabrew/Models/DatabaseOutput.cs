using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record DatabaseOutput
{
    /// <summary>
    /// The Glue connection that stores the connection information for the target database.
    /// </summary>
    [JsonPropertyName("GlueConnectionName")]
    public required string GlueConnectionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DatabaseOptions")]
    public required DatabaseTableOutputOptions DatabaseOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output mode to write into the database. Currently supported option: NEW_TABLE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseOutputMode")]
    public DatabaseOutputMode? DatabaseOutputMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
