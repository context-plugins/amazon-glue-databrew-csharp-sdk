namespace AmazonGlueDatabrew.Requests.Jobs;

/// <summary>
/// The inputs of the DescribeJobRun operation.
/// </summary>
public sealed record DescribeJobRunRequest
{
    /// <summary>
    /// The name of the job being processed during this run.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The unique identifier of the job run.
    /// </summary>
    public required string RunId { get; init; }
}
