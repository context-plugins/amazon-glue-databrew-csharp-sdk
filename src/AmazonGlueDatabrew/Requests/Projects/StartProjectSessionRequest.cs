using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Projects;

/// <summary>
/// The inputs of the StartProjectSession operation.
/// </summary>
public sealed record StartProjectSessionRequest
{
    /// <summary>
    /// The name of the project to act upon.
    /// </summary>
    public required string Name { get; init; }

    public ProjectsStartProjectSessionRequest? Body { get; init; }
}
