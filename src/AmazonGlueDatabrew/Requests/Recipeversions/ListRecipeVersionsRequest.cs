namespace AmazonGlueDatabrew.Requests.Recipeversions;

/// <summary>
/// The inputs of the ListRecipeVersions operation.
/// </summary>
public sealed record ListRecipeVersionsRequest
{
    /// <summary>
    /// The name of the recipe for which to return version information.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The maximum number of results to return in this request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token returned by a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
