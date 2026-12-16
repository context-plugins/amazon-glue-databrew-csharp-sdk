<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recipeversions — operations

Accessor: `client.Recipeversions` · Source: `src/AmazonGlueDatabrew/Api/Recipeversions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRecipeVersion2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecipeVersion2(DeleteRecipeVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `RecipeVersion`
- **Returns**: `DeleteRecipeVersionResponse`
- **Result**: `Task<ApiResult<DeleteRecipeVersionResponse, DeleteRecipeVersion2Error>> DeleteRecipeVersion2AsResult(DeleteRecipeVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRecipeVersion2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecipeVersion2Request` | `src/AmazonGlueDatabrew/Requests/Recipeversions/DeleteRecipeVersion2Request.cs` |
| `DeleteRecipeVersionResponse` | `src/AmazonGlueDatabrew/Models/DeleteRecipeVersionResponse.cs` |
| `DeleteRecipeVersion2Error` | `src/AmazonGlueDatabrew/Errors/DeleteRecipeVersion2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### ListRecipeVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListRecipeVersions(ListRecipeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `name` ← `Name`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRecipeVersionsResponse`
- **Result**: `Task<ApiResult<ListRecipeVersionsResponse, ListRecipeVersionsError>> ListRecipeVersionsAsResult(ListRecipeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRecipeVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecipeVersionsRequest` | `src/AmazonGlueDatabrew/Requests/Recipeversions/ListRecipeVersionsRequest.cs` |
| `ListRecipeVersionsResponse` | `src/AmazonGlueDatabrew/Models/ListRecipeVersionsResponse.cs` |
| `ListRecipeVersionsError` | `src/AmazonGlueDatabrew/Errors/ListRecipeVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |

