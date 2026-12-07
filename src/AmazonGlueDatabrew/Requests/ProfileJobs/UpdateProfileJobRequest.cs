using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.ProfileJobs;

/// <summary>
/// The inputs of the UpdateProfileJob operation.
/// </summary>
public sealed record UpdateProfileJobRequest
{
    /// <summary>
    /// The name of the job to be updated.
    /// </summary>
    public required string Name { get; init; }

    public ProfileJobsRequestUpdateProfileJob? Body { get; init; }
}
