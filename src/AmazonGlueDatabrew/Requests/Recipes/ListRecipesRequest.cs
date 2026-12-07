namespace AmazonGlueDatabrew.Requests.Recipes;

/// <summary>
/// The inputs of the ListRecipes operation.
/// </summary>
public sealed record ListRecipesRequest
{
    /// <summary>
    /// The maximum number of results to return in this request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token returned by a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Return only those recipes with a version identifier of LATEST_WORKING or LATEST_PUBLISHED. If RecipeVersion is omitted, ListRecipes returns all of the LATEST_PUBLISHED recipe versions. Valid values: LATEST_WORKING | LATEST_PUBLISHED
    /// </summary>
    public string? RecipeVersion { get; init; }
}
