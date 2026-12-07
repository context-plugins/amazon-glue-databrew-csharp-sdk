using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Recipes;

/// <summary>
/// The inputs of the UpdateRecipe operation.
/// </summary>
public sealed record UpdateRecipeRequest
{
    /// <summary>
    /// The name of the recipe to be updated.
    /// </summary>
    public required string Name { get; init; }

    public RecipesRequestUpdateRecipe? Body { get; init; }
}
