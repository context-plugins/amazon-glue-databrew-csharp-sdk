using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record Project
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The date and time that the project was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who crated the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The dataset that the project is to act upon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetName")]
    public string? DatasetName { get; init; }

    /// <summary>
    /// The last modification date and time for the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last modified the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// The unique name of a project.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of a recipe that will be developed during a project session.
    /// </summary>
    [JsonPropertyName("RecipeName")]
    public required string RecipeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sample")]
    public Sample? Sample { get; init; }

    /// <summary>
    /// Metadata tags that have been applied to the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the role that will be assumed for this project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user that opened the project for use.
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

    public virtual bool Equals(Project? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && CreateDate.ValueEquals(other.CreateDate)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && DatasetName.ValueEquals(other.DatasetName)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && Name.ValueEquals(other.Name)
            && RecipeName.ValueEquals(other.RecipeName)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && Sample.ValueEquals(other.Sample)
            && Tags.ValueEquals(other.Tags)
            && RoleArn.ValueEquals(other.RoleArn)
            && OpenedBy.ValueEquals(other.OpenedBy)
            && OpenDate.ValueEquals(other.OpenDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(CreateDate);
        hash.AddValue(CreatedBy);
        hash.AddValue(DatasetName);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(Name);
        hash.AddValue(RecipeName);
        hash.AddValue(ResourceArn);
        hash.AddValue(Sample);
        hash.AddValue(Tags);
        hash.AddValue(RoleArn);
        hash.AddValue(OpenedBy);
        hash.AddValue(OpenDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
