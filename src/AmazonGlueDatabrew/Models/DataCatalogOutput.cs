using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record DataCatalogOutput
{
    /// <summary>
    /// The unique identifier of the Amazon Web Services account that holds the Data Catalog that stores the data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogId")]
    public string? CatalogId { get; init; }

    /// <summary>
    /// The name of a database in the Data Catalog.
    /// </summary>
    [JsonPropertyName("DatabaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of a table in the Data Catalog.
    /// </summary>
    [JsonPropertyName("TableName")]
    public required string TableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Options")]
    public S3TableOutputOptions? S3Options { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseOptions")]
    public DatabaseTableOutputOptions? DatabaseOptions { get; init; }

    /// <summary>
    /// A value that, if true, means that any data in the location specified for output is overwritten with new output. Not supported with DatabaseOptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Overwrite")]
    public bool? Overwrite { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
