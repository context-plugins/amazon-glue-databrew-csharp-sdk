namespace AmazonGlueDatabrew.Requests.Projects;

/// <summary>
/// The inputs of the DeleteProject operation.
/// </summary>
public sealed record DeleteProjectRequest
{
    /// <summary>
    /// The name of the project to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
