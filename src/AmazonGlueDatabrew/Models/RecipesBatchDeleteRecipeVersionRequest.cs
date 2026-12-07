using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Extensions;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew.Models;

public record RecipesBatchDeleteRecipeVersionRequest
{
    /// <summary>
    /// An array of version identifiers, for the recipe versions to be deleted. You can specify numeric versions (X.Y) or LATEST_WORKING. LATEST_PUBLISHED is not supported.
    /// </summary>
    [JsonPropertyName("RecipeVersions")]
    public required IReadOnlyList<string> RecipeVersions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecipesBatchDeleteRecipeVersionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecipeVersions.ValueEquals(other.RecipeVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecipeVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
