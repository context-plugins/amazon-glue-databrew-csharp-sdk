using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Projects;

/// <summary>
/// The inputs of the UpdateProject operation.
/// </summary>
public sealed record UpdateProjectRequest
{
    /// <summary>
    /// The name of the project to be updated.
    /// </summary>
    public required string Name { get; init; }

    public ProjectsRequestUpdateProject? Body { get; init; }
}
