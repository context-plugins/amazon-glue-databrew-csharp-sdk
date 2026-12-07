using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record StartJobRunResponse
{
    /// <summary>
    /// A system-generated identifier for this particular job run.
    /// </summary>
    [JsonPropertyName("RunId")]
    public required string RunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
