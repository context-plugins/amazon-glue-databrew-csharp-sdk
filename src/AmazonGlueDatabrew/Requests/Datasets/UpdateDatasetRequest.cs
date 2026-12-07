using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Datasets;

/// <summary>
/// The inputs of the UpdateDataset operation.
/// </summary>
public sealed record UpdateDatasetRequest
{
    /// <summary>
    /// The name of the dataset to be updated.
    /// </summary>
    public required string Name { get; init; }

    public DatasetsRequestUpdateDataset? Body { get; init; }
}
