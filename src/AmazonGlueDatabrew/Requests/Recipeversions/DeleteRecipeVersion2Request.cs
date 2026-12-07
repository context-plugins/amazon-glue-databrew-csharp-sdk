namespace AmazonGlueDatabrew.Requests.Recipeversions;

/// <summary>
/// The inputs of the DeleteRecipeVersion2 operation.
/// </summary>
public sealed record DeleteRecipeVersion2Request
{
    /// <summary>
    /// The name of the recipe.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The version of the recipe to be deleted. You can specify a numeric versions (X.Y) or LATEST_WORKING. LATEST_PUBLISHED is not supported.
    /// </summary>
    public required string RecipeVersion { get; init; }
}
