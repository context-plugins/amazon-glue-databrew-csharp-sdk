using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.RecipeJobs;

/// <summary>
/// The inputs of the CreateRecipeJob operation.
/// </summary>
public sealed record CreateRecipeJobRequest
{
    public RecipeJobsRequest? Body { get; init; }
}
