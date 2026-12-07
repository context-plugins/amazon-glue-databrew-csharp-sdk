namespace AmazonGlueDatabrew.Requests.Recipes;

/// <summary>
/// The inputs of the DescribeRecipe operation.
/// </summary>
public sealed record DescribeRecipeRequest
{
    /// <summary>
    /// The name of the recipe to be described.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The recipe version identifier. If this parameter isn't specified, then the latest published version is returned.
    /// </summary>
    public string? RecipeVersion { get; init; }
}
