<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProfileJobs — operations

Accessor: `client.ProfileJobs` · Source: `src/AmazonGlueDatabrew/Api/ProfileJobs.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProfileJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProfileJob(CreateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateProfileJobResponse`
- **Result**: `Task<ApiResult<CreateProfileJobResponse, CreateProfileJobError>> CreateProfileJobAsResult(CreateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProfileJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProfileJobRequest` | `src/AmazonGlueDatabrew/Requests/ProfileJobs/CreateProfileJobRequest.cs` |
| `ProfileJobsRequest` | `src/AmazonGlueDatabrew/Models/ProfileJobsRequest.cs` |
| `CreateProfileJobResponse` | `src/AmazonGlueDatabrew/Models/CreateProfileJobResponse.cs` |
| `CreateProfileJobError` | `src/AmazonGlueDatabrew/Errors/CreateProfileJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGlueDatabrew/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### UpdateProfileJob

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProfileJob(UpdateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateProfileJobResponse`
- **Result**: `Task<ApiResult<UpdateProfileJobResponse, UpdateProfileJobError>> UpdateProfileJobAsResult(UpdateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProfileJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProfileJobRequest` | `src/AmazonGlueDatabrew/Requests/ProfileJobs/UpdateProfileJobRequest.cs` |
| `ProfileJobsRequestUpdateProfileJob` | `src/AmazonGlueDatabrew/Models/ProfileJobsRequestUpdateProfileJob.cs` |
| `UpdateProfileJobResponse` | `src/AmazonGlueDatabrew/Models/UpdateProfileJobResponse.cs` |
| `UpdateProfileJobError` | `src/AmazonGlueDatabrew/Errors/UpdateProfileJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGlueDatabrew/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

