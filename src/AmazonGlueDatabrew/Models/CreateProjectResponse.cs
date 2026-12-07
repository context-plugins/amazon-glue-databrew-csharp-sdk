using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record CreateProjectResponse
{
    /// <summary>
    /// The name of the project that you created.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
