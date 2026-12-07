using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record DescribeProjectResponse
{
    /// <summary>
    /// The date and time that the project was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The identifier (user name) of the user who created the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The dataset associated with the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetName")]
    public string? DatasetName { get; init; }

    /// <summary>
    /// The date and time that the project was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The identifier (user name) of the user who last modified the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// The name of the project.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The recipe associated with this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeName")]
    public string? RecipeName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sample")]
    public Sample? Sample { get; init; }

    /// <summary>
    /// The ARN of the Identity and Access Management (IAM) role to be assumed when DataBrew runs the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// Metadata tags associated with this project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Describes the current state of the session: PROVISIONING - allocating resources for the session. INITIALIZING - getting the session ready for first use. ASSIGNED - the session is ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionStatus")]
    public SessionStatus? SessionStatus { get; init; }

    /// <summary>
    /// The identifier (user name) of the user that opened the project for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenedBy")]
    public string? OpenedBy { get; init; }

    /// <summary>
    /// The date and time when the project was opened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpenDate")]
    public DateTimeOffset? OpenDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeProjectResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreateDate.ValueEquals(other.CreateDate)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && DatasetName.ValueEquals(other.DatasetName)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && Name.ValueEquals(other.Name)
            && RecipeName.ValueEquals(other.RecipeName)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && Sample.ValueEquals(other.Sample)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && SessionStatus.ValueEquals(other.SessionStatus)
            && OpenedBy.ValueEquals(other.OpenedBy)
            && OpenDate.ValueEquals(other.OpenDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreateDate);
        hash.AddValue(CreatedBy);
        hash.AddValue(DatasetName);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(Name);
        hash.AddValue(RecipeName);
        hash.AddValue(ResourceArn);
        hash.AddValue(Sample);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(SessionStatus);
        hash.AddValue(OpenedBy);
        hash.AddValue(OpenDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
