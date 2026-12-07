namespace AmazonGlueDatabrew.Requests.Projects;

/// <summary>
/// The inputs of the DescribeProject operation.
/// </summary>
public sealed record DescribeProjectRequest
{
    /// <summary>
    /// The name of the project to be described.
    /// </summary>
    public required string Name { get; init; }
}
