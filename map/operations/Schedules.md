<!-- Generated file — do not edit; regenerated with the SDK. -->

# Schedules — operations

Accessor: `client.Schedules` · Source: `src/AmazonGlueDatabrew/Api/Schedules.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSchedule(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateScheduleResponse`
- **Result**: `Task<ApiResult<CreateScheduleResponse, CreateScheduleError>> CreateScheduleAsResult(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduleRequest` | `src/AmazonGlueDatabrew/Requests/Schedules/CreateScheduleRequest.cs` |
| `SchedulesRequest` | `src/AmazonGlueDatabrew/Models/SchedulesRequest.cs` |
| `CreateScheduleResponse` | `src/AmazonGlueDatabrew/Models/CreateScheduleResponse.cs` |
| `CreateScheduleError` | `src/AmazonGlueDatabrew/Errors/CreateScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DeleteSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSchedule(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteScheduleResponse`
- **Result**: `Task<ApiResult<DeleteScheduleResponse, DeleteScheduleError>> DeleteScheduleAsResult(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduleRequest` | `src/AmazonGlueDatabrew/Requests/Schedules/DeleteScheduleRequest.cs` |
| `DeleteScheduleResponse` | `src/AmazonGlueDatabrew/Models/DeleteScheduleResponse.cs` |
| `DeleteScheduleError` | `src/AmazonGlueDatabrew/Errors/DeleteScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### DescribeSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSchedule(DescribeScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeScheduleResponse`
- **Result**: `Task<ApiResult<DescribeScheduleResponse, DescribeScheduleError>> DescribeScheduleAsResult(DescribeScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScheduleRequest` | `src/AmazonGlueDatabrew/Requests/Schedules/DescribeScheduleRequest.cs` |
| `DescribeScheduleResponse` | `src/AmazonGlueDatabrew/Models/DescribeScheduleResponse.cs` |
| `DescribeScheduleError` | `src/AmazonGlueDatabrew/Errors/DescribeScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListSchedules

- **Auth**: `options.Sigv4`
- **Signature**: `ListSchedules(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `jobName` ← `JobName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSchedulesResponse`
- **Result**: `Task<ApiResult<ListSchedulesResponse, ListSchedulesError>> ListSchedulesAsResult(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSchedulesRequest` | `src/AmazonGlueDatabrew/Requests/Schedules/ListSchedulesRequest.cs` |
| `ListSchedulesResponse` | `src/AmazonGlueDatabrew/Models/ListSchedulesResponse.cs` |
| `ListSchedulesError` | `src/AmazonGlueDatabrew/Errors/ListSchedulesError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |

### UpdateSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSchedule(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateScheduleResponse`
- **Result**: `Task<ApiResult<UpdateScheduleResponse, UpdateScheduleError>> UpdateScheduleAsResult(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduleRequest` | `src/AmazonGlueDatabrew/Requests/Schedules/UpdateScheduleRequest.cs` |
| `SchedulesRequestUpdateSchedule` | `src/AmazonGlueDatabrew/Models/SchedulesRequestUpdateSchedule.cs` |
| `UpdateScheduleResponse` | `src/AmazonGlueDatabrew/Models/UpdateScheduleResponse.cs` |
| `UpdateScheduleError` | `src/AmazonGlueDatabrew/Errors/UpdateScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

