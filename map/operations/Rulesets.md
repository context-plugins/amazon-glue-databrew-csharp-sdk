<!-- Generated file — do not edit; regenerated with the SDK. -->

# Rulesets — operations

Accessor: `client.Rulesets` · Source: `src/AmazonGlueDatabrew/Api/Rulesets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRuleset

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRuleset(CreateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRulesetResponse`
- **Result**: `Task<ApiResult<CreateRulesetResponse, CreateRulesetError>> CreateRulesetAsResult(CreateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRulesetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRulesetRequest` | `src/AmazonGlueDatabrew/Requests/Rulesets/CreateRulesetRequest.cs` |
| `RulesetsRequest` | `src/AmazonGlueDatabrew/Models/RulesetsRequest.cs` |
| `CreateRulesetResponse` | `src/AmazonGlueDatabrew/Models/CreateRulesetResponse.cs` |
| `CreateRulesetError` | `src/AmazonGlueDatabrew/Errors/CreateRulesetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DeleteRuleset

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRuleset(DeleteRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteRulesetResponse`
- **Result**: `Task<ApiResult<DeleteRulesetResponse, DeleteRulesetError>> DeleteRulesetAsResult(DeleteRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRulesetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRulesetRequest` | `src/AmazonGlueDatabrew/Requests/Rulesets/DeleteRulesetRequest.cs` |
| `DeleteRulesetResponse` | `src/AmazonGlueDatabrew/Models/DeleteRulesetResponse.cs` |
| `DeleteRulesetError` | `src/AmazonGlueDatabrew/Errors/DeleteRulesetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DescribeRuleset

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRuleset(DescribeRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DescribeRulesetResponse`
- **Result**: `Task<ApiResult<DescribeRulesetResponse, DescribeRulesetError>> DescribeRulesetAsResult(DescribeRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRulesetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRulesetRequest` | `src/AmazonGlueDatabrew/Requests/Rulesets/DescribeRulesetRequest.cs` |
| `DescribeRulesetResponse` | `src/AmazonGlueDatabrew/Models/DescribeRulesetResponse.cs` |
| `DescribeRulesetError` | `src/AmazonGlueDatabrew/Errors/DescribeRulesetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListRulesets

- **Auth**: `options.Sigv4`
- **Signature**: `ListRulesets(ListRulesetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `targetArn` ← `TargetArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRulesetsResponse`
- **Result**: `Task<ApiResult<ListRulesetsResponse, ListRulesetsError>> ListRulesetsAsResult(ListRulesetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRulesetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRulesetsRequest` | `src/AmazonGlueDatabrew/Requests/Rulesets/ListRulesetsRequest.cs` |
| `ListRulesetsResponse` | `src/AmazonGlueDatabrew/Models/ListRulesetsResponse.cs` |
| `ListRulesetsError` | `src/AmazonGlueDatabrew/Errors/ListRulesetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### UpdateRuleset

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRuleset(UpdateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateRulesetResponse`
- **Result**: `Task<ApiResult<UpdateRulesetResponse, UpdateRulesetError>> UpdateRulesetAsResult(UpdateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRulesetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRulesetRequest` | `src/AmazonGlueDatabrew/Requests/Rulesets/UpdateRulesetRequest.cs` |
| `RulesetsRequestUpdateRuleset` | `src/AmazonGlueDatabrew/Models/RulesetsRequestUpdateRuleset.cs` |
| `UpdateRulesetResponse` | `src/AmazonGlueDatabrew/Models/UpdateRulesetResponse.cs` |
| `UpdateRulesetError` | `src/AmazonGlueDatabrew/Errors/UpdateRulesetError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

