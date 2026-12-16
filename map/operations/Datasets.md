<!-- Generated file — do not edit; regenerated with the SDK. -->

# Datasets — operations

Accessor: `client.Datasets` · Source: `src/AmazonGlueDatabrew/Api/Datasets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataset

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDatasetResponse`
- **Result**: `Task<ApiResult<CreateDatasetResponse, CreateDatasetError>> CreateDatasetAsResult(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDatasetRequest` | `src/AmazonGlueDatabrew/Requests/Datasets/CreateDatasetRequest.cs` |
| `DatasetsRequest` | `src/AmazonGlueDatabrew/Models/DatasetsRequest.cs` |
| `CreateDatasetResponse` | `src/AmazonGlueDatabrew/Models/CreateDatasetResponse.cs` |
| `CreateDatasetError` | `src/AmazonGlueDatabrew/Errors/CreateDatasetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGlueDatabrew/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DeleteDataset

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteDatasetResponse`
- **Result**: `Task<ApiResult<DeleteDatasetResponse, DeleteDatasetError>> DeleteDatasetAsResult(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDatasetRequest` | `src/AmazonGlueDatabrew/Requests/Datasets/DeleteDatasetRequest.cs` |
| `DeleteDatasetResponse` | `src/AmazonGlueDatabrew/Models/DeleteDatasetResponse.cs` |
| `DeleteDatasetError` | `src/AmazonGlueDatabrew/Errors/DeleteDatasetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DescribeDataset

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeDatasetResponse`
- **Result**: `Task<ApiResult<DescribeDatasetResponse, DescribeDatasetError>> DescribeDatasetAsResult(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDatasetRequest` | `src/AmazonGlueDatabrew/Requests/Datasets/DescribeDatasetRequest.cs` |
| `DescribeDatasetResponse` | `src/AmazonGlueDatabrew/Models/DescribeDatasetResponse.cs` |
| `DescribeDatasetError` | `src/AmazonGlueDatabrew/Errors/DescribeDatasetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListDatasets

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDatasetsResponse`
- **Result**: `Task<ApiResult<ListDatasetsResponse, ListDatasetsError>> ListDatasetsAsResult(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatasetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetsRequest` | `src/AmazonGlueDatabrew/Requests/Datasets/ListDatasetsRequest.cs` |
| `ListDatasetsResponse` | `src/AmazonGlueDatabrew/Models/ListDatasetsResponse.cs` |
| `ListDatasetsError` | `src/AmazonGlueDatabrew/Errors/ListDatasetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |

### UpdateDataset

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateDatasetResponse`
- **Result**: `Task<ApiResult<UpdateDatasetResponse, UpdateDatasetError>> UpdateDatasetAsResult(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDatasetRequest` | `src/AmazonGlueDatabrew/Requests/Datasets/UpdateDatasetRequest.cs` |
| `DatasetsRequestUpdateDataset` | `src/AmazonGlueDatabrew/Models/DatasetsRequestUpdateDataset.cs` |
| `UpdateDatasetResponse` | `src/AmazonGlueDatabrew/Models/UpdateDatasetResponse.cs` |
| `UpdateDatasetError` | `src/AmazonGlueDatabrew/Errors/UpdateDatasetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGlueDatabrew/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

