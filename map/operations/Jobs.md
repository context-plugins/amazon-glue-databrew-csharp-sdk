<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonGlueDatabrew/Api/Jobs.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteJob

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteJobResponse`
- **Result**: `Task<ApiResult<DeleteJobResponse, DeleteJobError>> DeleteJobAsResult(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/DeleteJobRequest.cs` |
| `DeleteJobResponse` | `src/AmazonGlueDatabrew/Models/DeleteJobResponse.cs` |
| `DeleteJobError` | `src/AmazonGlueDatabrew/Errors/DeleteJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DescribeJob

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJob(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeJobResponse`
- **Result**: `Task<ApiResult<DescribeJobResponse, DescribeJobError>> DescribeJobAsResult(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/DescribeJobRequest.cs` |
| `DescribeJobResponse` | `src/AmazonGlueDatabrew/Models/DescribeJobResponse.cs` |
| `DescribeJobError` | `src/AmazonGlueDatabrew/Errors/DescribeJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### DescribeJobRun

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobRun(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `RunId`
- **Returns**: `DescribeJobRunResponse`
- **Result**: `Task<ApiResult<DescribeJobRunResponse, DescribeJobRunError>> DescribeJobRunAsResult(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobRunRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/DescribeJobRunRequest.cs` |
| `DescribeJobRunResponse` | `src/AmazonGlueDatabrew/Models/DescribeJobRunResponse.cs` |
| `DescribeJobRunError` | `src/AmazonGlueDatabrew/Errors/DescribeJobRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListJobRuns

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobRuns(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobRunsResponse`
- **Result**: `Task<ApiResult<ListJobRunsResponse, ListJobRunsError>> ListJobRunsAsResult(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobRunsRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/ListJobRunsRequest.cs` |
| `ListJobRunsResponse` | `src/AmazonGlueDatabrew/Models/ListJobRunsResponse.cs` |
| `ListJobRunsError` | `src/AmazonGlueDatabrew/Errors/ListJobRunsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `datasetName` ← `DatasetName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `projectName` ← `ProjectName`
- **Returns**: `ListJobsResponse`
- **Result**: `Task<ApiResult<ListJobsResponse, ListJobsError>> ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobsRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/ListJobsRequest.cs` |
| `ListJobsResponse` | `src/AmazonGlueDatabrew/Models/ListJobsResponse.cs` |
| `ListJobsError` | `src/AmazonGlueDatabrew/Errors/ListJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |

### StartJobRun

- **Auth**: `options.Sigv4`
- **Signature**: `StartJobRun(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `StartJobRunResponse`
- **Result**: `Task<ApiResult<StartJobRunResponse, StartJobRunError>> StartJobRunAsResult(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartJobRunRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/StartJobRunRequest.cs` |
| `StartJobRunResponse` | `src/AmazonGlueDatabrew/Models/StartJobRunResponse.cs` |
| `StartJobRunError` | `src/AmazonGlueDatabrew/Errors/StartJobRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### StopJobRun

- **Auth**: `options.Sigv4`
- **Signature**: `StopJobRun(StopJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `RunId`
- **Returns**: `StopJobRunResponse`
- **Result**: `Task<ApiResult<StopJobRunResponse, StopJobRunError>> StopJobRunAsResult(StopJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopJobRunRequest` | `src/AmazonGlueDatabrew/Requests/Jobs/StopJobRunRequest.cs` |
| `StopJobRunResponse` | `src/AmazonGlueDatabrew/Models/StopJobRunResponse.cs` |
| `StopJobRunError` | `src/AmazonGlueDatabrew/Errors/StopJobRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

