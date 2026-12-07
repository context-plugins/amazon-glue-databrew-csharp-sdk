using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Recipes;

/// <summary>
/// The inputs of the CreateRecipe operation.
/// </summary>
public sealed record CreateRecipeRequest
{
    public RecipesRequest? Body { get; init; }
}
