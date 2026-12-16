<!-- Generated file — do not edit; regenerated with the SDK. -->

# Recipes — operations

Accessor: `client.Recipes` · Source: `src/AmazonGlueDatabrew/Api/Recipes.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchDeleteRecipeVersion

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteRecipeVersion(BatchDeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `BatchDeleteRecipeVersionResponse`
- **Result**: `Task<ApiResult<BatchDeleteRecipeVersionResponse, BatchDeleteRecipeVersionError>> BatchDeleteRecipeVersionAsResult(BatchDeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteRecipeVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteRecipeVersionRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/BatchDeleteRecipeVersionRequest.cs` |
| `RecipesBatchDeleteRecipeVersionRequest` | `src/AmazonGlueDatabrew/Models/RecipesBatchDeleteRecipeVersionRequest.cs` |
| `BatchDeleteRecipeVersionResponse` | `src/AmazonGlueDatabrew/Models/BatchDeleteRecipeVersionResponse.cs` |
| `BatchDeleteRecipeVersionError` | `src/AmazonGlueDatabrew/Errors/BatchDeleteRecipeVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### CreateRecipe

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRecipe(CreateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateRecipeResponse`
- **Result**: `Task<ApiResult<CreateRecipeResponse, CreateRecipeError>> CreateRecipeAsResult(CreateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRecipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecipeRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/CreateRecipeRequest.cs` |
| `RecipesRequest` | `src/AmazonGlueDatabrew/Models/RecipesRequest.cs` |
| `CreateRecipeResponse` | `src/AmazonGlueDatabrew/Models/CreateRecipeResponse.cs` |
| `CreateRecipeError` | `src/AmazonGlueDatabrew/Errors/CreateRecipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DeleteRecipeVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRecipeVersion(DeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `RecipeVersion`
- **Returns**: `DeleteRecipeVersionResponse`
- **Result**: `Task<ApiResult<DeleteRecipeVersionResponse, DeleteRecipeVersionError>> DeleteRecipeVersionAsResult(DeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRecipeVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecipeVersionRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/DeleteRecipeVersionRequest.cs` |
| `DeleteRecipeVersionResponse` | `src/AmazonGlueDatabrew/Models/DeleteRecipeVersionResponse.cs` |
| `DeleteRecipeVersionError` | `src/AmazonGlueDatabrew/Errors/DeleteRecipeVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonGlueDatabrew/Models/ConflictException.cs` |

### DescribeRecipe

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRecipe(DescribeRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `recipeVersion` ← `RecipeVersion`
- **Returns**: `DescribeRecipeResponse`
- **Result**: `Task<ApiResult<DescribeRecipeResponse, DescribeRecipeError>> DescribeRecipeAsResult(DescribeRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRecipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRecipeRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/DescribeRecipeRequest.cs` |
| `DescribeRecipeResponse` | `src/AmazonGlueDatabrew/Models/DescribeRecipeResponse.cs` |
| `DescribeRecipeError` | `src/AmazonGlueDatabrew/Errors/DescribeRecipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### ListRecipes

- **Auth**: `options.Sigv4`
- **Signature**: `ListRecipes(ListRecipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `recipeVersion` ← `RecipeVersion`
- **Returns**: `ListRecipesResponse`
- **Result**: `Task<ApiResult<ListRecipesResponse, ListRecipesError>> ListRecipesAsResult(ListRecipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRecipesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecipesRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/ListRecipesRequest.cs` |
| `ListRecipesResponse` | `src/AmazonGlueDatabrew/Models/ListRecipesResponse.cs` |
| `ListRecipesError` | `src/AmazonGlueDatabrew/Errors/ListRecipesError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |

### PublishRecipe

- **Auth**: `options.Sigv4`
- **Signature**: `PublishRecipe(PublishRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `PublishRecipeResponse`
- **Result**: `Task<ApiResult<PublishRecipeResponse, PublishRecipeError>> PublishRecipeAsResult(PublishRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PublishRecipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublishRecipeRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/PublishRecipeRequest.cs` |
| `RecipesPublishRecipeRequest` | `src/AmazonGlueDatabrew/Models/RecipesPublishRecipeRequest.cs` |
| `PublishRecipeResponse` | `src/AmazonGlueDatabrew/Models/PublishRecipeResponse.cs` |
| `PublishRecipeError` | `src/AmazonGlueDatabrew/Errors/PublishRecipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonGlueDatabrew/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

### UpdateRecipe

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRecipe(UpdateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateRecipeResponse`
- **Result**: `Task<ApiResult<UpdateRecipeResponse, UpdateRecipeError>> UpdateRecipeAsResult(UpdateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRecipeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRecipeRequest` | `src/AmazonGlueDatabrew/Requests/Recipes/UpdateRecipeRequest.cs` |
| `RecipesRequestUpdateRecipe` | `src/AmazonGlueDatabrew/Models/RecipesRequestUpdateRecipe.cs` |
| `UpdateRecipeResponse` | `src/AmazonGlueDatabrew/Models/UpdateRecipeResponse.cs` |
| `UpdateRecipeError` | `src/AmazonGlueDatabrew/Errors/UpdateRecipeError.cs` |
| `ValidationExceptionModel` | `src/AmazonGlueDatabrew/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonGlueDatabrew/Models/ResourceNotFoundException.cs` |

