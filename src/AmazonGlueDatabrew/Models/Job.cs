using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record Job
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who created the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The date and time that the job was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// A dataset that the job is to process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetName")]
    public string? DatasetName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an encryption key that is used to protect the job output. For more information, see Encrypting data written by DataBrew jobs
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
    /// The unique name of the job.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job type of the job, which must be one of the following: PROFILE - A job to analyze a dataset, to determine its size, data types, data distribution, and more. RECIPE - A job to apply one or more transformations to a dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeJob? Type { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last modified the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// The modification date and time of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The current status of Amazon CloudWatch logging for the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogSubscription")]
    public LogSubscriptionJob? LogSubscription { get; init; }

    /// <summary>
    /// The maximum number of nodes that can be consumed when the job processes data.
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
    /// One or more artifacts that represent output from running the job.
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
    /// The name of the project that the job is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectName")]
    public string? ProjectName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeReference")]
    public RecipeReference? RecipeReference { get; init; }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) for the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the role to be assumed for this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The job's timeout in minutes. A job that attempts to run longer than this timeout period ends with a status of TIMEOUT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timeout")]
    public int? Timeout { get; init; }

    /// <summary>
    /// Metadata tags that have been applied to the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobSample")]
    public JobSample? JobSample { get; init; }

    /// <summary>
    /// List of validation configurations that are applied to the profile job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationConfigurations")]
    public IReadOnlyList<ValidationConfiguration>? ValidationConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Job? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreateDate.ValueEquals(other.CreateDate)
            && DatasetName.ValueEquals(other.DatasetName)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && EncryptionMode.ValueEquals(other.EncryptionMode)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && LogSubscription.ValueEquals(other.LogSubscription)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && MaxRetries.ValueEquals(other.MaxRetries)
            && Outputs.ValueEquals(other.Outputs)
            && DataCatalogOutputs.ValueEquals(other.DataCatalogOutputs)
            && DatabaseOutputs.ValueEquals(other.DatabaseOutputs)
            && ProjectName.ValueEquals(other.ProjectName)
            && RecipeReference.ValueEquals(other.RecipeReference)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && Timeout.ValueEquals(other.Timeout)
            && Tags.ValueEquals(other.Tags)
            && JobSample.ValueEquals(other.JobSample)
            && ValidationConfigurations.ValueEquals(other.ValidationConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreateDate);
        hash.AddValue(DatasetName);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(EncryptionMode);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(LogSubscription);
        hash.AddValue(MaxCapacity);
        hash.AddValue(MaxRetries);
        hash.AddValue(Outputs);
        hash.AddValue(DataCatalogOutputs);
        hash.AddValue(DatabaseOutputs);
        hash.AddValue(ProjectName);
        hash.AddValue(RecipeReference);
        hash.AddValue(ResourceArn);
        hash.AddValue(RoleArn);
        hash.AddValue(Timeout);
        hash.AddValue(Tags);
        hash.AddValue(JobSample);
        hash.AddValue(ValidationConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
