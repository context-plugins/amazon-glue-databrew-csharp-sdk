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
using AmazonGlueDatabrew.Requests.RecipeJobs;

namespace AmazonGlueDatabrew.Api;

public sealed class RecipeJobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RecipeJobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Recipe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRecipeJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecipeJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new job to transform input data, using steps defined in an existing Glue DataBrew recipe
    /// </remarks>
    public Task<CreateRecipeJobResponse> CreateRecipeJob(CreateRecipeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipeJobs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecipeJobResponse>(),
            CreateRecipeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Recipe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRecipeJobResponse"/> of <see cref="CreateRecipeJobError"/> instance.</returns>
    /// <remarks>
    /// Creates a new job to transform input data, using steps defined in an existing Glue DataBrew recipe
    /// </remarks>
    public Task<ApiResult<CreateRecipeJobResponse, CreateRecipeJobError>> CreateRecipeJobAsResult(CreateRecipeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipeJobs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRecipeJobResponse>(),
            CreateRecipeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Recipe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRecipeJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRecipeJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the definition of an existing DataBrew recipe job.
    /// </remarks>
    public Task<UpdateRecipeJobResponse> UpdateRecipeJob(UpdateRecipeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/recipeJobs/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRecipeJobResponse>(),
            UpdateRecipeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Recipe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRecipeJobResponse"/> of <see cref="UpdateRecipeJobError"/> instance.</returns>
    /// <remarks>
    /// Modifies the definition of an existing DataBrew recipe job.
    /// </remarks>
    public Task<ApiResult<UpdateRecipeJobResponse, UpdateRecipeJobError>> UpdateRecipeJobAsResult(UpdateRecipeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/recipeJobs/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRecipeJobResponse>(),
            UpdateRecipeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
