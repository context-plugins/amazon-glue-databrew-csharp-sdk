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
using AmazonGlueDatabrew.Requests.Recipeversions;

namespace AmazonGlueDatabrew.Api;

public sealed class Recipeversions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Recipeversions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Recipe Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRecipeVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRecipeVersion2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a single version of a DataBrew recipe.
    /// </remarks>
    public Task<DeleteRecipeVersionResponse> DeleteRecipeVersion2(DeleteRecipeVersion2Request request,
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
            DeleteRecipeVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Recipe Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRecipeVersionResponse"/> of <see cref="DeleteRecipeVersion2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes a single version of a DataBrew recipe.
    /// </remarks>
    public Task<ApiResult<DeleteRecipeVersionResponse, DeleteRecipeVersion2Error>> DeleteRecipeVersion2AsResult(DeleteRecipeVersion2Request request,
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
            DeleteRecipeVersion2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recipe Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRecipeVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecipeVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the versions of a particular DataBrew recipe, except for LATEST_WORKING.
    /// </remarks>
    public Task<ListRecipeVersionsResponse> ListRecipeVersions(ListRecipeVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipeVersions"),
            [],
            [
                new Param("name", request.Name),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecipeVersionsResponse>(),
            ListRecipeVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Recipe Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRecipeVersionsResponse"/> of <see cref="ListRecipeVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the versions of a particular DataBrew recipe, except for LATEST_WORKING.
    /// </remarks>
    public Task<ApiResult<ListRecipeVersionsResponse, ListRecipeVersionsError>> ListRecipeVersionsAsResult(ListRecipeVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipeVersions"),
            [],
            [
                new Param("name", request.Name),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRecipeVersionsResponse>(),
            ListRecipeVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
