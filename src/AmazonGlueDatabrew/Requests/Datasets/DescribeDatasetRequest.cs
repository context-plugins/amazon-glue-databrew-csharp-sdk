namespace AmazonGlueDatabrew.Requests.Datasets;

/// <summary>
/// The inputs of the DescribeDataset operation.
/// </summary>
public sealed record DescribeDatasetRequest
{
    /// <summary>
    /// The name of the dataset to be described.
    /// </summary>
    public required string Name { get; init; }
}
