using AmazonGlueDatabrew.Models;

namespace AmazonGlueDatabrew.Requests.Datasets;

/// <summary>
/// The inputs of the CreateDataset operation.
/// </summary>
public sealed record CreateDatasetRequest
{
    public DatasetsRequest? Body { get; init; }
}
