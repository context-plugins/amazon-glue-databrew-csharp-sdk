namespace AmazonGlueDatabrew.Requests.Jobs;

/// <summary>
/// The inputs of the DescribeJob operation.
/// </summary>
public sealed record DescribeJobRequest
{
    /// <summary>
    /// The name of the job to be described.
    /// </summary>
    public required string Name { get; init; }
}
