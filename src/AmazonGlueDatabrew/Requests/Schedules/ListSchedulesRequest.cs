namespace AmazonGlueDatabrew.Requests.Schedules;

/// <summary>
/// The inputs of the ListSchedules operation.
/// </summary>
public sealed record ListSchedulesRequest
{
    /// <summary>
    /// The name of the job that these schedules apply to.
    /// </summary>
    public string? JobName { get; init; }

    /// <summary>
    /// The maximum number of results to return in this request.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token returned by a previous call to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
