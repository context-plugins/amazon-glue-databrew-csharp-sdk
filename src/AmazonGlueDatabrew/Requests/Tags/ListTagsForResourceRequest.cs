namespace AmazonGlueDatabrew.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) string that uniquely identifies the DataBrew resource.
    /// </summary>
    public required string ResourceArn { get; init; }
}
