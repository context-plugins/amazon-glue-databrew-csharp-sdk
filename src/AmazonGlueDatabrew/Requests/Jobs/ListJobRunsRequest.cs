namespace AmazonGlueDatabrew.Requests.Jobs;

/// <summary>
/// The inputs of the ListJobRuns operation.
/// </summary>
public sealed record ListJobRunsRequest
{
    /// <summary>
    /// The name of the job.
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
