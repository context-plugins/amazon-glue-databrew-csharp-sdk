using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.ProfileJobs;

/// <summary>
/// The inputs of the CreateProfileJob operation.
/// </summary>
public sealed record CreateProfileJobRequest
{
    public ProfileJobsRequest? Body { get; init; }
}
