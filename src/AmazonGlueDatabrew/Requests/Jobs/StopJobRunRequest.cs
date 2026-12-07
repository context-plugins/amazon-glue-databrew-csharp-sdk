namespace AmazonGlueDatabrew.Requests.Jobs;

/// <summary>
/// The inputs of the StopJobRun operation.
/// </summary>
public sealed record StopJobRunRequest
{
    /// <summary>
    /// The name of the job to be stopped.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The ID of the job run to be stopped.
    /// </summary>
    public required string RunId { get; init; }
}
