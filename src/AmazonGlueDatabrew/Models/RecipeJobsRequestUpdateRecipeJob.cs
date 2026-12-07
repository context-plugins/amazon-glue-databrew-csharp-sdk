using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record RecipeJobsRequestUpdateRecipeJob
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of an encryption key that is used to protect the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// The encryption mode for the job, which can be one of the following: SSE-KMS - Server-side encryption with keys managed by KMS. SSE-S3 - Server-side encryption with keys managed by Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionMode")]
    public EncryptionMode? EncryptionMode { get; init; }

    /// <summary>
    /// Enables or disables Amazon CloudWatch logging for the job. If logging is enabled, CloudWatch writes one log stream for each job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogSubscription")]
    public LogSubscriptionAwsGlueDataBrewProfileJobsApi? LogSubscription { get; init; }

    /// <summary>
    /// The maximum number of nodes that DataBrew can consume when the job processes data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCapacity")]
    public int? MaxCapacity { get; init; }

    /// <summary>
    /// The maximum number of times to retry the job after a job run fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRetries")]
    public int? MaxRetries { get; init; }

    /// <summary>
    /// One or more artifacts that represent the output from running the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<Output>? Outputs { get; init; }

    /// <summary>
    /// One or more artifacts that represent the Glue Data Catalog output from running the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataCatalogOutputs")]
    public IReadOnlyList<DataCatalogOutput>? DataCatalogOutputs { get; init; }

    /// <summary>
    /// Represents a list of JDBC database output objects which defines the output destination for a DataBrew recipe job to write into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseOutputs")]
    public IReadOnlyList<DatabaseOutput>? DatabaseOutputs { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Identity and Access Management (IAM) role to be assumed when DataBrew runs the job.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job's timeout in minutes. A job that attempts to run longer than this timeout period ends with a status of TIMEOUT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeout")]
    public int? Timeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecipeJobsRequestUpdateRecipeJob? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && EncryptionMode.ValueEquals(other.EncryptionMode)
            && LogSubscription.ValueEquals(other.LogSubscription)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && MaxRetries.ValueEquals(other.MaxRetries)
            && Outputs.ValueEquals(other.Outputs)
            && DataCatalogOutputs.ValueEquals(other.DataCatalogOutputs)
            && DatabaseOutputs.ValueEquals(other.DatabaseOutputs)
            && RoleArn.ValueEquals(other.RoleArn)
            && Timeout.ValueEquals(other.Timeout)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(EncryptionMode);
        hash.AddValue(LogSubscription);
        hash.AddValue(MaxCapacity);
        hash.AddValue(MaxRetries);
        hash.AddValue(Outputs);
        hash.AddValue(DataCatalogOutputs);
        hash.AddValue(DatabaseOutputs);
        hash.AddValue(RoleArn);
        hash.AddValue(Timeout);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
