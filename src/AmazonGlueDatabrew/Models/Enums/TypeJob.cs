using System;
using System.Text.Json.Serialization;
using AmazonGlueDatabrew.Core.Enum;

namespace AmazonGlueDatabrew.Models.Enums;

/// <summary>
/// The job type of the job, which must be one of the following: PROFILE - A job to analyze a dataset, to determine its size, data types, data distribution, and more. RECIPE - A job to apply one or more transformations to a dataset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeJob>))]
public sealed class TypeJob : OpenStringEnum<TypeJob>
{
    private TypeJob(string value) : base(value)
    {
    }

    public static readonly TypeJob Profile = new("PROFILE");

    public static readonly TypeJob Recipe = new("RECIPE");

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
