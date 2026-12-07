using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record DescribeJobRunResponse
{
    /// <summary>
    /// The number of times that DataBrew has attempted to run the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attempt")]
    public int? Attempt { get; init; }

    /// <summary>
    /// The date and time when the job completed processing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

    /// <summary>
    /// The name of the dataset for the job to process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetName")]
    public string? DatasetName { get; init; }

    /// <summary>
    /// A message indicating an error (if any) that was encountered when the job ran.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// The amount of time, in seconds, during which the job run consumed resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionTime")]
    public int? ExecutionTime { get; init; }

    /// <summary>
    /// The name of the job being processed during this run.
    /// </summary>
    [JsonPropertyName("JobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProfileConfiguration")]
    public ProfileConfiguration? ProfileConfiguration { get; init; }

    /// <summary>
    /// List of validation configurations that are applied to the profile job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationConfigurations")]
    public IReadOnlyList<ValidationConfiguration>? ValidationConfigurations { get; init; }

    /// <summary>
    /// The unique identifier of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunId")]
    public string? RunId { get; init; }

    /// <summary>
    /// The current state of the job run entity itself.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    /// <summary>
    /// The current status of Amazon CloudWatch logging for the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogSubscription")]
    public LogSubscriptionVariantUhmntv? LogSubscription { get; init; }

    /// <summary>
    /// The name of an Amazon CloudWatch log group, where the job writes diagnostic messages when it runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroupName")]
    public string? LogGroupName { get; init; }

    /// <summary>
    /// One or more output artifacts from a job run.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeReference")]
    public RecipeReference? RecipeReference { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who started the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedBy")]
    public string? StartedBy { get; init; }

    /// <summary>
    /// The date and time when the job run began.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedOn")]
    public DateTimeOffset? StartedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobSample")]
    public JobSample? JobSample { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeJobRunResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attempt.ValueEquals(other.Attempt)
            && CompletedOn.ValueEquals(other.CompletedOn)
            && DatasetName.ValueEquals(other.DatasetName)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && ExecutionTime.ValueEquals(other.ExecutionTime)
            && JobName.ValueEquals(other.JobName)
            && ProfileConfiguration.ValueEquals(other.ProfileConfiguration)
            && ValidationConfigurations.ValueEquals(other.ValidationConfigurations)
            && RunId.ValueEquals(other.RunId)
            && State.ValueEquals(other.State)
            && LogSubscription.ValueEquals(other.LogSubscription)
            && LogGroupName.ValueEquals(other.LogGroupName)
            && Outputs.ValueEquals(other.Outputs)
            && DataCatalogOutputs.ValueEquals(other.DataCatalogOutputs)
            && DatabaseOutputs.ValueEquals(other.DatabaseOutputs)
            && RecipeReference.ValueEquals(other.RecipeReference)
            && StartedBy.ValueEquals(other.StartedBy)
            && StartedOn.ValueEquals(other.StartedOn)
            && JobSample.ValueEquals(other.JobSample)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attempt);
        hash.AddValue(CompletedOn);
        hash.AddValue(DatasetName);
        hash.AddValue(ErrorMessage);
        hash.AddValue(ExecutionTime);
        hash.AddValue(JobName);
        hash.AddValue(ProfileConfiguration);
        hash.AddValue(ValidationConfigurations);
        hash.AddValue(RunId);
        hash.AddValue(State);
        hash.AddValue(LogSubscription);
        hash.AddValue(LogGroupName);
        hash.AddValue(Outputs);
        hash.AddValue(DataCatalogOutputs);
        hash.AddValue(DatabaseOutputs);
        hash.AddValue(RecipeReference);
        hash.AddValue(StartedBy);
        hash.AddValue(StartedOn);
        hash.AddValue(JobSample);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
