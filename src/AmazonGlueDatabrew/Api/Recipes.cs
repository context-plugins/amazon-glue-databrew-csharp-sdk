using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonGlueDatabrew.Core;
using AmazonGlueDatabrew.Core.Exceptions;
using AmazonGlueDatabrew.Core.Models;
using AmazonGlueDatabrew.Core.Request;
using AmazonGlueDatabrew.Core.Response;
using AmazonGlueDatabrew.Errors;
using AmazonGlueDatabrew.Models;
using AmazonGlueDatabrew.Requests.Recipes;

namespace AmazonGlueDatabrew.Api;

public sealed class Recipes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Recipes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Delete Recipe Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteRecipeVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteRecipeVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes one or more versions of a recipe at a time. The entire request will be rejected if: The recipe does not exist. There is an invalid version identifier in the list of versions. The version list is empty. The version list size exceeds 50. The version list contains duplicate entries. The request will complete successfully, but with partial failures, if: A version does not exist. A version is being used by a job. You specify LATEST_WORKING, but it's being used by a project. The version fails to be deleted. The LATEST_WORKING version will only be deleted if the recipe has no other versions. If you try to delete LATEST_WORKING while other versions exist (or if they can't be deleted), then LATEST_WORKING will be listed as partial failure in the response.
    /// </remarks>
    public Task<BatchDeleteRecipeVersionResponse> BatchDeleteRecipeVersion(BatchDeleteRecipeVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes/{Name}/batchDeleteRecipeVersion"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteRecipeVersionResponse>(),
            BatchDeleteRecipeVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Recipe Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDeleteRecipeVersionResponse"/> of <see cref="BatchDeleteRecipeVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes one or more versions of a recipe at a time. The entire request will be rejected if: The recipe does not exist. There is an invalid version identifier in the list of versions. The version list is empty. The version list size exceeds 50. The version list contains duplicate entries. The request will complete successfully, but with partial failures, if: A version does not exist. A version is being used by a job. You specify LATEST_WORKING, but it's being used by a project. The version fails to be deleted. The LATEST_WORKING version will only be deleted if the recipe has no other versions. If you try to delete LATEST_WORKING while other versions exist (or if they can't be deleted), then LATEST_WORKING will be listed as partial failure in the response.
    /// </remarks>
    public Task<ApiResult<BatchDeleteRecipeVersionResponse, BatchDeleteRecipeVersionError>> BatchDeleteRecipeVersionAsResult(BatchDeleteRecipeVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes/{Name}/batchDeleteRecipeVersion"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteRecipeVersionResponse>(),
            BatchDeleteRecipeVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRecipeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecipeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new DataBrew recipe.
    /// </remarks>
    public Task<CreateRecipeResponse> CreateRecipe(CreateRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecipeResponse>(),
            CreateRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRecipeResponse"/> of <see cref="CreateRecipeError"/> instance.</returns>
    /// <remarks>
    /// Creates a new DataBrew recipe.
    /// </remarks>
    public Task<ApiResult<CreateRecipeResponse, CreateRecipeError>> CreateRecipeAsResult(CreateRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecipeResponse>(),
            CreateRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recipe Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRecipeVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRecipeVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a single version of a DataBrew recipe.
    /// </remarks>
    public Task<DeleteRecipeVersionResponse> DeleteRecipeVersion(DeleteRecipeVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes/{Name}/recipeVersion/{RecipeVersion}"),
            [new TemplateParam("Name", request.Name), new TemplateParam("RecipeVersion", request.RecipeVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRecipeVersionResponse>(),
            DeleteRecipeVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recipe Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRecipeVersionResponse"/> of <see cref="DeleteRecipeVersionError"/> instance.</returns>
    /// <remarks>
    /// Deletes a single version of a DataBrew recipe.
    /// </remarks>
    public Task<ApiResult<DeleteRecipeVersionResponse, DeleteRecipeVersionError>> DeleteRecipeVersionAsResult(DeleteRecipeVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes/{Name}/recipeVersion/{RecipeVersion}"),
            [new TemplateParam("Name", request.Name), new TemplateParam("RecipeVersion", request.RecipeVersion)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRecipeVersionResponse>(),
            DeleteRecipeVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeRecipeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeRecipeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the definition of a specific DataBrew recipe corresponding to a particular version.
    /// </remarks>
    public Task<DescribeRecipeResponse> DescribeRecipe(DescribeRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("recipeVersion", request.RecipeVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeRecipeResponse>(),
            DescribeRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeRecipeResponse"/> of <see cref="DescribeRecipeError"/> instance.</returns>
    /// <remarks>
    /// Returns the definition of a specific DataBrew recipe corresponding to a particular version.
    /// </remarks>
    public Task<ApiResult<DescribeRecipeResponse, DescribeRecipeError>> DescribeRecipeAsResult(DescribeRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("recipeVersion", request.RecipeVersion)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeRecipeResponse>(),
            DescribeRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recipes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecipesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecipesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the DataBrew recipes that are defined.
    /// </remarks>
    public Task<ListRecipesResponse> ListRecipes(ListRecipesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("recipeVersion", request.RecipeVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecipesResponse>(),
            ListRecipesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recipes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRecipesResponse"/> of <see cref="ListRecipesError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the DataBrew recipes that are defined.
    /// </remarks>
    public Task<ApiResult<ListRecipesResponse, ListRecipesError>> ListRecipesAsResult(ListRecipesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("recipeVersion", request.RecipeVersion),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecipesResponse>(),
            ListRecipesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Publish Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PublishRecipeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PublishRecipeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Publishes a new version of a DataBrew recipe.
    /// </remarks>
    public Task<PublishRecipeResponse> PublishRecipe(PublishRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes/{Name}/publishRecipe"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PublishRecipeResponse>(),
            PublishRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Publish Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PublishRecipeResponse"/> of <see cref="PublishRecipeError"/> instance.</returns>
    /// <remarks>
    /// Publishes a new version of a DataBrew recipe.
    /// </remarks>
    public Task<ApiResult<PublishRecipeResponse, PublishRecipeError>> PublishRecipeAsResult(PublishRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes/{Name}/publishRecipe"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PublishRecipeResponse>(),
            PublishRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRecipeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRecipeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the definition of the LATEST_WORKING version of a DataBrew recipe.
    /// </remarks>
    public Task<UpdateRecipeResponse> UpdateRecipe(UpdateRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipes/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRecipeResponse>(),
            UpdateRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Recipe
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRecipeResponse"/> of <see cref="UpdateRecipeError"/> instance.</returns>
    /// <remarks>
    /// Modifies the definition of the LATEST_WORKING version of a DataBrew recipe.
    /// </remarks>
    public Task<ApiResult<UpdateRecipeResponse, UpdateRecipeError>> UpdateRecipeAsResult(UpdateRecipeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipes/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRecipeResponse>(),
            UpdateRecipeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
