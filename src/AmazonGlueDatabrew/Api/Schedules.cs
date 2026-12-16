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
using AmazonGlueDatabrew.Requests.Schedules;

namespace AmazonGlueDatabrew.Api;

public sealed class Schedules
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Schedules(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new schedule for one or more DataBrew jobs. Jobs can be run at a specific date and time, or at regular intervals.
    /// </remarks>
    public Task<CreateScheduleResponse> CreateSchedule(CreateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScheduleResponse>(),
            CreateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateScheduleResponse"/> of <see cref="CreateScheduleError"/> instance.</returns>
    /// <remarks>
    /// Creates a new schedule for one or more DataBrew jobs. Jobs can be run at a specific date and time, or at regular intervals.
    /// </remarks>
    public Task<ApiResult<CreateScheduleResponse, CreateScheduleError>> CreateScheduleAsResult(CreateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScheduleResponse>(),
            CreateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified DataBrew schedule.
    /// </remarks>
    public Task<DeleteScheduleResponse> DeleteSchedule(DeleteScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteScheduleResponse>(),
            DeleteScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteScheduleResponse"/> of <see cref="DeleteScheduleError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified DataBrew schedule.
    /// </remarks>
    public Task<ApiResult<DeleteScheduleResponse, DeleteScheduleError>> DeleteScheduleAsResult(DeleteScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteScheduleResponse>(),
            DeleteScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the definition of a specific DataBrew schedule.
    /// </remarks>
    public Task<DescribeScheduleResponse> DescribeSchedule(DescribeScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeScheduleResponse>(),
            DescribeScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeScheduleResponse"/> of <see cref="DescribeScheduleError"/> instance.</returns>
    /// <remarks>
    /// Returns the definition of a specific DataBrew schedule.
    /// </remarks>
    public Task<ApiResult<DescribeScheduleResponse, DescribeScheduleError>> DescribeScheduleAsResult(DescribeScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeScheduleResponse>(),
            DescribeScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSchedulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the DataBrew schedules that are defined.
    /// </remarks>
    public Task<ListSchedulesResponse> ListSchedules(ListSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules"),
            [],
            [
                new Param("jobName", request.JobName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchedulesResponse>(),
            ListSchedulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSchedulesResponse"/> of <see cref="ListSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Lists the DataBrew schedules that are defined.
    /// </remarks>
    public Task<ApiResult<ListSchedulesResponse, ListSchedulesError>> ListSchedulesAsResult(ListSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules"),
            [],
            [
                new Param("jobName", request.JobName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchedulesResponse>(),
            ListSchedulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the definition of an existing DataBrew schedule.
    /// </remarks>
    public Task<UpdateScheduleResponse> UpdateSchedule(UpdateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateScheduleResponse>(),
            UpdateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateScheduleResponse"/> of <see cref="UpdateScheduleError"/> instance.</returns>
    /// <remarks>
    /// Modifies the definition of an existing DataBrew schedule.
    /// </remarks>
    public Task<ApiResult<UpdateScheduleResponse, UpdateScheduleError>> UpdateScheduleAsResult(UpdateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateScheduleResponse>(),
            UpdateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
