using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.RecipeJobs;

/// <summary>
/// The inputs of the UpdateRecipeJob operation.
/// </summary>
public sealed record UpdateRecipeJobRequest
{
    /// <summary>
    /// The name of the job to update.
    /// </summary>
    public required string Name { get; init; }

    public RecipeJobsRequestUpdateRecipeJob? Body { get; init; }
}
