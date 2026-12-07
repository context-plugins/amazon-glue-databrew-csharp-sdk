using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Recipes;

/// <summary>
/// The inputs of the PublishRecipe operation.
/// </summary>
public sealed record PublishRecipeRequest
{
    /// <summary>
    /// The name of the recipe to be published.
    /// </summary>
    public required string Name { get; init; }

    public RecipesPublishRecipeRequest? Body { get; init; }
}
