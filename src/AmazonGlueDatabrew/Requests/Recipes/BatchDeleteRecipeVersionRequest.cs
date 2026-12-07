using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Recipes;

/// <summary>
/// The inputs of the BatchDeleteRecipeVersion operation.
/// </summary>
public sealed record BatchDeleteRecipeVersionRequest
{
    /// <summary>
    /// The name of the recipe whose versions are to be deleted.
    /// </summary>
    public required string Name { get; init; }

    public RecipesBatchDeleteRecipeVersionRequest? Body { get; init; }
}
