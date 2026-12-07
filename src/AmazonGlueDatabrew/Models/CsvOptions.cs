using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record CsvOptions
{
    /// <summary>
    /// A single character that specifies the delimiter being used in the CSV file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Delimiter")]
    public string? Delimiter { get; init; }

    /// <summary>
    /// A variable that specifies whether the first row in the file is parsed as the header. If this value is false, column names are auto-generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeaderRow")]
    public bool? HeaderRow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
