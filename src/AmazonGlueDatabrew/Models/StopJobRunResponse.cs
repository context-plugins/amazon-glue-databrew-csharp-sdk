using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record StopJobRunResponse
{
    /// <summary>
    /// The ID of the job run that you stopped.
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
