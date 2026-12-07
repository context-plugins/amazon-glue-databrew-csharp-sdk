using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The job type, which must be one of the following: PROFILE - The job analyzes the dataset to determine its size, data types, data distribution, and more. RECIPE - The job applies one or more transformations to a dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsGlueDataBrewJobsApi>))]
public sealed class TypeAwsGlueDataBrewJobsApi : OpenStringEnum<TypeAwsGlueDataBrewJobsApi>
{
    private TypeAwsGlueDataBrewJobsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsGlueDataBrewJobsApi Profile = new("PROFILE");

    public static readonly TypeAwsGlueDataBrewJobsApi Recipe = new("RECIPE");

    public TResult Match<TResult>(Func<TResult> onProfile, Func<TResult> onRecipe, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Profile => onProfile(),
            _ when this == Recipe => onRecipe(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfile, Action onRecipe, Action<string> otherwise)
    {
        if (this == Profile) onProfile();
        else if (this == Recipe) onRecipe();
        else otherwise(Value);
    }
}
