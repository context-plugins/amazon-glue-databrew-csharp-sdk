using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record DescribeJobResponse
{
    /// <summary>
    /// The date and time that the job was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The identifier (user name) of the user associated with the creation of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The dataset that the job acts upon.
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
    /// The name of the job.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job type, which must be one of the following: PROFILE - The job analyzes the dataset to determine its size, data types, data distribution, and more. RECIPE - The job applies one or more transformations to a dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsGlueDataBrewJobsApi? Type { get; init; }

    /// <summary>
    /// The identifier (user name) of the user who last modified the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// The date and time that the job was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// Indicates whether Amazon CloudWatch logging is enabled for this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogSubscription")]
    public LogSubscription? LogSubscription { get; init; }

    /// <summary>
    /// The maximum number of compute nodes that DataBrew can consume when the job processes data.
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
    /// The DataBrew project associated with this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectName")]
    public string? ProjectName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileConfiguration")]
    public ProfileConfiguration? ProfileConfiguration { get; init; }

    /// <summary>
    /// List of validation configurations that are applied to the profile job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationConfigurations")]
    public IReadOnlyList<ValidationConfiguration>? ValidationConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeReference")]
    public RecipeReference? RecipeReference { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The ARN of the Identity and Access Management (IAM) role to be assumed when DataBrew runs the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// Metadata tags associated with this job.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobSample")]
    public JobSample? JobSample { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeJobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreateDate.ValueEquals(other.CreateDate)
            && CreatedBy.ValueEquals(other.CreatedBy)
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
            && ProfileConfiguration.ValueEquals(other.ProfileConfiguration)
            && ValidationConfigurations.ValueEquals(other.ValidationConfigurations)
            && RecipeReference.ValueEquals(other.RecipeReference)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && Timeout.ValueEquals(other.Timeout)
            && JobSample.ValueEquals(other.JobSample)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreateDate);
        hash.AddValue(CreatedBy);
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
        hash.AddValue(ProfileConfiguration);
        hash.AddValue(ValidationConfigurations);
        hash.AddValue(RecipeReference);
        hash.AddValue(ResourceArn);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(Timeout);
        hash.AddValue(JobSample);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
