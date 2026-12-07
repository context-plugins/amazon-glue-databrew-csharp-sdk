namespace AmazonGlueDatabrew.Requests.Jobs;

/// <summary>
/// The inputs of the DeleteJob operation.
/// </summary>
public sealed record DeleteJobRequest
{
    /// <summary>
    /// The name of the job to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
