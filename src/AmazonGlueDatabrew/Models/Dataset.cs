using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Models.Enums;

namespace AmazonGlueDatabrew.Models;

public record Dataset
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who created the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The date and time that the dataset was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The unique name of the dataset.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file format of a dataset that is created from an Amazon S3 file or folder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public Format? Format { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FormatOptions")]
    public FormatOptions? FormatOptions { get; init; }

    [JsonPropertyName("Input")]
    public required Input Input
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The last modification date and time of the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last modified the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// The location of the data for the dataset, either Amazon S3 or the Glue Data Catalog.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public Source? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PathOptions")]
    public PathOptions? PathOptions { get; init; }

    /// <summary>
    /// Metadata tags that have been applied to the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) for the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Dataset? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreateDate.ValueEquals(other.CreateDate)
            && Name.ValueEquals(other.Name)
            && Format.ValueEquals(other.Format)
            && FormatOptions.ValueEquals(other.FormatOptions)
            && Input.ValueEquals(other.Input)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && Source.ValueEquals(other.Source)
            && PathOptions.ValueEquals(other.PathOptions)
            && Tags.ValueEquals(other.Tags)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreateDate);
        hash.AddValue(Name);
        hash.AddValue(Format);
        hash.AddValue(FormatOptions);
        hash.AddValue(Input);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(Source);
        hash.AddValue(PathOptions);
        hash.AddValue(Tags);
        hash.AddValue(ResourceArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
