namespace AmazonGlueDatabrew.Requests.Datasets;

/// <summary>
/// The inputs of the DeleteDataset operation.
/// </summary>
public sealed record DeleteDatasetRequest
{
    /// <summary>
    /// The name of the dataset to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
