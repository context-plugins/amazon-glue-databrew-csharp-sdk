<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecipeJobs — operations

Accessor: `client.RecipeJobs` · Source: `src/AmazonGlueDatabrew/Api/RecipeJobs.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecipeJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRecipeJob(CreateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRecipeJobResponse`
- **Result**: `Task<ApiResult<CreateRecipeJobResponse, CreateRecipeJobError>> CreateRecipeJobAsResult(CreateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRecipeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecipeJobRequest` | `src/AmazonGlueDatabrew/Requests/RecipeJobs/CreateRecipeJobRequest.cs` |
| `RecipeJobsRequest` | `src/AmazonGlueDatabrew/Models/RecipeJobsRequest.cs` |
| `CreateRecipeJobResponse` | `src/AmazonGlueDatabrew/Models/CreateRecipeJobResponse.cs` |
| `CreateRecipeJobError` | `src/AmazonGlueDatabrew/Errors/CreateRecipeJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonGlueDatabrew/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### UpdateRecipeJob

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRecipeJob(UpdateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateRecipeJobResponse`
- **Result**: `Task<ApiResult<UpdateRecipeJobResponse, UpdateRecipeJobError>> UpdateRecipeJobAsResult(UpdateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRecipeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRecipeJobRequest` | `src/AmazonGlueDatabrew/Requests/RecipeJobs/UpdateRecipeJobRequest.cs` |
| `RecipeJobsRequestUpdateRecipeJob` | `src/AmazonGlueDatabrew/Models/RecipeJobsRequestUpdateRecipeJob.cs` |
| `UpdateRecipeJobResponse` | `src/AmazonGlueDatabrew/Models/UpdateRecipeJobResponse.cs` |
| `UpdateRecipeJobError` | `src/AmazonGlueDatabrew/Errors/UpdateRecipeJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonGlueDatabrew/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

