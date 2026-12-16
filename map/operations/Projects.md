<!-- Generated file — do not edit; regenerated with the SDK. -->

# Projects — operations

Accessor: `client.Projects` · Source: `src/AmazonGlueDatabrew/Api/Projects.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateProject

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateProjectResponse`
- **Result**: `Task<ApiResult<CreateProjectResponse, CreateProjectError>> CreateProjectAsResult(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProjectRequest` | `src/AmazonGlueDatabrew/Requests/Projects/CreateProjectRequest.cs` |
| `ProjectsRequest` | `src/AmazonGlueDatabrew/Models/ProjectsRequest.cs` |
| `CreateProjectResponse` | `src/AmazonGlueDatabrew/Models/CreateProjectResponse.cs` |
| `CreateProjectError` | `src/AmazonGlueDatabrew/Errors/CreateProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonGlueDatabrew/Models/InternalServerException.cs` |

### DeleteProject

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteProjectResponse`
- **Result**: `Task<ApiResult<DeleteProjectResponse, DeleteProjectError>> DeleteProjectAsResult(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProjectRequest` | `src/AmazonGlueDatabrew/Requests/Projects/DeleteProjectRequest.cs` |
| `DeleteProjectResponse` | `src/AmazonGlueDatabrew/Models/DeleteProjectResponse.cs` |
| `DeleteProjectError` | `src/AmazonGlueDatabrew/Errors/DeleteProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DescribeProject

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProject(DescribeProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeProjectResponse`
- **Result**: `Task<ApiResult<DescribeProjectResponse, DescribeProjectError>> DescribeProjectAsResult(DescribeProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProjectRequest` | `src/AmazonGlueDatabrew/Requests/Projects/DescribeProjectRequest.cs` |
| `DescribeProjectResponse` | `src/AmazonGlueDatabrew/Models/DescribeProjectResponse.cs` |
| `DescribeProjectError` | `src/AmazonGlueDatabrew/Errors/DescribeProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListProjects

- **Auth**: `options.Sigv4`
- **Signature**: `ListProjects(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListProjectsResponse`
- **Result**: `Task<ApiResult<ListProjectsResponse, ListProjectsError>> ListProjectsAsResult(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProjectsRequest` | `src/AmazonGlueDatabrew/Requests/Projects/ListProjectsRequest.cs` |
| `ListProjectsResponse` | `src/AmazonGlueDatabrew/Models/ListProjectsResponse.cs` |
| `ListProjectsError` | `src/AmazonGlueDatabrew/Errors/ListProjectsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |

### SendProjectSessionAction

- **Auth**: `options.Sigv4`
- **Signature**: `SendProjectSessionAction(SendProjectSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `SendProjectSessionActionResponse`
- **Result**: `Task<ApiResult<SendProjectSessionActionResponse, SendProjectSessionActionError>> SendProjectSessionActionAsResult(SendProjectSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendProjectSessionActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendProjectSessionActionRequest` | `src/AmazonGlueDatabrew/Requests/Projects/SendProjectSessionActionRequest.cs` |
| `ProjectsSendProjectSessionActionRequest` | `src/AmazonGlueDatabrew/Models/ProjectsSendProjectSessionActionRequest.cs` |
| `SendProjectSessionActionResponse` | `src/AmazonGlueDatabrew/Models/SendProjectSessionActionResponse.cs` |
| `SendProjectSessionActionError` | `src/AmazonGlueDatabrew/Errors/SendProjectSessionActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### StartProjectSession

- **Auth**: `options.Sigv4`
- **Signature**: `StartProjectSession(StartProjectSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `StartProjectSessionResponse`
- **Result**: `Task<ApiResult<StartProjectSessionResponse, StartProjectSessionError>> StartProjectSessionAsResult(StartProjectSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartProjectSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartProjectSessionRequest` | `src/AmazonGlueDatabrew/Requests/Projects/StartProjectSessionRequest.cs` |
| `ProjectsStartProjectSessionRequest` | `src/AmazonGlueDatabrew/Models/ProjectsStartProjectSessionRequest.cs` |
| `StartProjectSessionResponse` | `src/AmazonGlueDatabrew/Models/StartProjectSessionResponse.cs` |
| `StartProjectSessionError` | `src/AmazonGlueDatabrew/Errors/StartProjectSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### UpdateProject

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateProjectResponse`
- **Result**: `Task<ApiResult<UpdateProjectResponse, UpdateProjectError>> UpdateProjectAsResult(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProjectRequest` | `src/AmazonGlueDatabrew/Requests/Projects/UpdateProjectRequest.cs` |
| `ProjectsRequestUpdateProject` | `src/AmazonGlueDatabrew/Models/ProjectsRequestUpdateProject.cs` |
| `UpdateProjectResponse` | `src/AmazonGlueDatabrew/Models/UpdateProjectResponse.cs` |
| `UpdateProjectError` | `src/AmazonGlueDatabrew/Errors/UpdateProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

