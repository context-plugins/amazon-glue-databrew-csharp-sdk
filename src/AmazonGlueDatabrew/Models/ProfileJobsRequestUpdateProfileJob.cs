using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record ProfileJobsRequestUpdateProfileJob
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public ProfileConfiguration? Configuration { get; init; }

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
    public EncryptionModeProfileJobsRequest? EncryptionMode { get; init; }

    /// <summary>
    /// Enables or disables Amazon CloudWatch logging for the job. If logging is enabled, CloudWatch writes one log stream for each job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogSubscription")]
    public LogSubscriptionAwsGlueDataBrewProfileJobsApi? LogSubscription { get; init; }

    /// <summary>
    /// The maximum number of compute nodes that DataBrew can use when the job processes data.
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

    [JsonPropertyName("OutputLocation")]
    public required S3Location OutputLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of validation configurations that are applied to the profile job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationConfigurations")]
    public IReadOnlyList<ValidationConfiguration>? ValidationConfigurations { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobSample")]
    public JobSample? JobSample { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileJobsRequestUpdateProfileJob? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Configuration.ValueEquals(other.Configuration)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && EncryptionMode.ValueEquals(other.EncryptionMode)
            && LogSubscription.ValueEquals(other.LogSubscription)
            && MaxCapacity.ValueEquals(other.MaxCapacity)
            && MaxRetries.ValueEquals(other.MaxRetries)
            && OutputLocation.ValueEquals(other.OutputLocation)
            && ValidationConfigurations.ValueEquals(other.ValidationConfigurations)
            && RoleArn.ValueEquals(other.RoleArn)
            && Timeout.ValueEquals(other.Timeout)
            && JobSample.ValueEquals(other.JobSample)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Configuration);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(EncryptionMode);
        hash.AddValue(LogSubscription);
        hash.AddValue(MaxCapacity);
        hash.AddValue(MaxRetries);
        hash.AddValue(OutputLocation);
        hash.AddValue(ValidationConfigurations);
        hash.AddValue(RoleArn);
        hash.AddValue(Timeout);
        hash.AddValue(JobSample);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
