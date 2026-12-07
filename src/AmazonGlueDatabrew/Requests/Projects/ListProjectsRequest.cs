namespace AmazonGlueDatabrew.Requests.Projects;

/// <summary>
/// The inputs of the ListProjects operation.
/// </summary>
public sealed record ListProjectsRequest
{
    /// <summary>
    /// The token returned by a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return in this request.
    /// </summary>
    public int? MaxResults { get; init; }
}
