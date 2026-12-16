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
using AmazonGlueDatabrew.Requests.Rulesets;

namespace AmazonGlueDatabrew.Api;

public sealed class Rulesets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Rulesets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRulesetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRulesetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new ruleset that can be used in a profile job to validate the data quality of a dataset.
    /// </remarks>
    public Task<CreateRulesetResponse> CreateRuleset(CreateRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rulesets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRulesetResponse>(),
            CreateRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRulesetResponse"/> of <see cref="CreateRulesetError"/> instance.</returns>
    /// <remarks>
    /// Creates a new ruleset that can be used in a profile job to validate the data quality of a dataset.
    /// </remarks>
    public Task<ApiResult<CreateRulesetResponse, CreateRulesetError>> CreateRulesetAsResult(CreateRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rulesets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRulesetResponse>(),
            CreateRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteRulesetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRulesetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a ruleset.
    /// </remarks>
    public Task<DeleteRulesetResponse> DeleteRuleset(DeleteRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rulesets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRulesetResponse>(),
            DeleteRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteRulesetResponse"/> of <see cref="DeleteRulesetError"/> instance.</returns>
    /// <remarks>
    /// Deletes a ruleset.
    /// </remarks>
    public Task<ApiResult<DeleteRulesetResponse, DeleteRulesetError>> DeleteRulesetAsResult(DeleteRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rulesets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteRulesetResponse>(),
            DeleteRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeRulesetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeRulesetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about the ruleset.
    /// </remarks>
    public Task<DescribeRulesetResponse> DescribeRuleset(DescribeRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rulesets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeRulesetResponse>(),
            DescribeRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeRulesetResponse"/> of <see cref="DescribeRulesetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves detailed information about the ruleset.
    /// </remarks>
    public Task<ApiResult<DescribeRulesetResponse, DescribeRulesetError>> DescribeRulesetAsResult(DescribeRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rulesets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeRulesetResponse>(),
            DescribeRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Rulesets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRulesetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRulesetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all rulesets available in the current account or rulesets associated with a specific resource (dataset).
    /// </remarks>
    public Task<ListRulesetsResponse> ListRulesets(ListRulesetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rulesets"),
            [],
            [
                new Param("targetArn", request.TargetArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRulesetsResponse>(),
            ListRulesetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Rulesets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRulesetsResponse"/> of <see cref="ListRulesetsError"/> instance.</returns>
    /// <remarks>
    /// List all rulesets available in the current account or rulesets associated with a specific resource (dataset).
    /// </remarks>
    public Task<ApiResult<ListRulesetsResponse, ListRulesetsError>> ListRulesetsAsResult(ListRulesetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rulesets"),
            [],
            [
                new Param("targetArn", request.TargetArn),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRulesetsResponse>(),
            ListRulesetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRulesetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRulesetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates specified ruleset.
    /// </remarks>
    public Task<UpdateRulesetResponse> UpdateRuleset(UpdateRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/rulesets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRulesetResponse>(),
            UpdateRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Ruleset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRulesetResponse"/> of <see cref="UpdateRulesetError"/> instance.</returns>
    /// <remarks>
    /// Updates specified ruleset.
    /// </remarks>
    public Task<ApiResult<UpdateRulesetResponse, UpdateRulesetError>> UpdateRulesetAsResult(UpdateRulesetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/rulesets/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRulesetResponse>(),
            UpdateRulesetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
