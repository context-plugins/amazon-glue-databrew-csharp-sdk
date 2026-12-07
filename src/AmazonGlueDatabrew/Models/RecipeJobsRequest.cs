using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record RecipeJobsRequest
{
    /// <summary>
    /// The name of the dataset that this job processes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetName")]
    public string? DatasetName { get; init; }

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
    /// A unique name for the job. Valid characters are alphanumeric (A-Z, a-z, 0-9), hyphen (-), period (.), and space.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Represents a list of JDBC database output objects which defines the output destination for a DataBrew recipe job to write to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseOutputs")]
    public IReadOnlyList<DatabaseOutput>? DatabaseOutputs { get; init; }

    /// <summary>
    /// Either the name of an existing project, or a combination of a recipe and a dataset to associate with the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectName")]
    public string? ProjectName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeReference")]
    public RecipeReference? RecipeReference { get; init; }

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
    /// Metadata tags to apply to this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The job's timeout in minutes. A job that attempts to run longer than this timeout period ends with a status of TIMEOUT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeout")]
    public int? Timeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecipeJobsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetName.ValueEquals(other.DatasetName)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && EncryptionMode.ValueEquals(other.EncryptionMode)
            && Name.ValueEquals(other.Name)
            && LogSubscription.ValueEquals(other.LogSubscription)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && MaxRetries.ValueEquals(other.MaxRetries)
            && Outputs.ValueEquals(other.Outputs)
            && DataCatalogOutputs.ValueEquals(other.DataCatalogOutputs)
            && DatabaseOutputs.ValueEquals(other.DatabaseOutputs)
            && ProjectName.ValueEquals(other.ProjectName)
            && RecipeReference.ValueEquals(other.RecipeReference)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && Timeout.ValueEquals(other.Timeout)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetName);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(EncryptionMode);
        hash.AddValue(Name);
        hash.AddValue(LogSubscription);
        hash.AddValue(MaxCapacity);
        hash.AddValue(MaxRetries);
        hash.AddValue(Outputs);
        hash.AddValue(DataCatalogOutputs);
        hash.AddValue(DatabaseOutputs);
        hash.AddValue(ProjectName);
        hash.AddValue(RecipeReference);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(Timeout);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
