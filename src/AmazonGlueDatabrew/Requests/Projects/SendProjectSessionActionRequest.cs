using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Projects;

/// <summary>
/// The inputs of the SendProjectSessionAction operation.
/// </summary>
public sealed record SendProjectSessionActionRequest
{
    /// <summary>
    /// The name of the project to apply the action to.
    /// </summary>
    public required string Name { get; init; }

    public ProjectsSendProjectSessionActionRequest? Body { get; init; }
}
