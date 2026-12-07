using System.Collections.Generic;

namespace AmazonGlueDatabrew.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// A DataBrew resource from which you want to remove a tag or tags. The value for this parameter is an Amazon Resource Name (ARN).
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys (names) of one or more tags to be removed.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
