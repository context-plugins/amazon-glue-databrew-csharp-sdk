using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record Recipe
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who created the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The date and time that the recipe was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who last modified the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// The last modification date and time of the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The name of the project that the recipe is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectName")]
    public string? ProjectName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user who published the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublishedBy")]
    public string? PublishedBy { get; init; }

    /// <summary>
    /// The date and time when the recipe was published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublishedDate")]
    public DateTimeOffset? PublishedDate { get; init; }

    /// <summary>
    /// The description of the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The unique name for the recipe.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// A list of steps that are defined by the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Steps")]
    public IReadOnlyList<RecipeStep>? Steps { get; init; }

    /// <summary>
    /// Metadata tags that have been applied to the recipe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The identifier for the version for the recipe. Must be one of the following: Numeric version (X.Y) - X and Y stand for major and minor version numbers. The maximum length of each is 6 digits, and neither can be negative values. Both X and Y are required, and "0.0" isn't a valid version. LATEST_WORKING - the most recent valid version being developed in a DataBrew project. LATEST_PUBLISHED - the most recent published version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecipeVersion")]
    public string? RecipeVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Recipe? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedBy.ValueEquals(other.CreatedBy)
            && CreateDate.ValueEquals(other.CreateDate)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && ProjectName.ValueEquals(other.ProjectName)
            && PublishedBy.ValueEquals(other.PublishedBy)
            && PublishedDate.ValueEquals(other.PublishedDate)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && Steps.ValueEquals(other.Steps)
            && Tags.ValueEquals(other.Tags)
            && RecipeVersion.ValueEquals(other.RecipeVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreateDate);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(ProjectName);
        hash.AddValue(PublishedBy);
        hash.AddValue(PublishedDate);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(ResourceArn);
        hash.AddValue(Steps);
        hash.AddValue(Tags);
        hash.AddValue(RecipeVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
