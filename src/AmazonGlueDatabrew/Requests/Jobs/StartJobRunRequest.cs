namespace AmazonGlueDatabrew.Requests.Jobs;

/// <summary>
/// The inputs of the StartJobRun operation.
/// </summary>
public sealed record StartJobRunRequest
{
    /// <summary>
    /// The name of the job to be run.
    /// </summary>
    public required string Name { get; init; }
}
