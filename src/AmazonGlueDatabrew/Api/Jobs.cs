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
using AmazonGlueDatabrew.Requests.Jobs;

namespace AmazonGlueDatabrew.Api;

public sealed class Jobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Jobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified DataBrew job.
    /// </remarks>
    public Task<DeleteJobResponse> DeleteJob(DeleteJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteJobResponse>(),
            DeleteJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteJobResponse"/> of <see cref="DeleteJobError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified DataBrew job.
    /// </remarks>
    public Task<ApiResult<DeleteJobResponse, DeleteJobError>> DeleteJobAsResult(DeleteJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteJobResponse>(),
            DeleteJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the definition of a specific DataBrew job.
    /// </remarks>
    public Task<DescribeJobResponse> DescribeJob(DescribeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobResponse>(),
            DescribeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeJobResponse"/> of <see cref="DescribeJobError"/> instance.</returns>
    /// <remarks>
    /// Returns the definition of a specific DataBrew job.
    /// </remarks>
    public Task<ApiResult<DescribeJobResponse, DescribeJobError>> DescribeJobAsResult(DescribeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobResponse>(),
            DescribeJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Represents one run of a DataBrew job.
    /// </remarks>
    public Task<DescribeJobRunResponse> DescribeJobRun(DescribeJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{Name}/jobRun/{RunId}"),
            [new TemplateParam("Name", request.Name), new TemplateParam("RunId", request.RunId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobRunResponse>(),
            DescribeJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeJobRunResponse"/> of <see cref="DescribeJobRunError"/> instance.</returns>
    /// <remarks>
    /// Represents one run of a DataBrew job.
    /// </remarks>
    public Task<ApiResult<DescribeJobRunResponse, DescribeJobRunError>> DescribeJobRunAsResult(DescribeJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{Name}/jobRun/{RunId}"),
            [new TemplateParam("Name", request.Name), new TemplateParam("RunId", request.RunId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobRunResponse>(),
            DescribeJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobRunsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the previous runs of a particular DataBrew job.
    /// </remarks>
    public Task<ListJobRunsResponse> ListJobRuns(ListJobRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{Name}/jobRuns"),
            [new TemplateParam("Name", request.Name)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobRunsResponse>(),
            ListJobRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobRunsResponse"/> of <see cref="ListJobRunsError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the previous runs of a particular DataBrew job.
    /// </remarks>
    public Task<ApiResult<ListJobRunsResponse, ListJobRunsError>> ListJobRunsAsResult(ListJobRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{Name}/jobRuns"),
            [new TemplateParam("Name", request.Name)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobRunsResponse>(),
            ListJobRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all of the DataBrew jobs that are defined.
    /// </remarks>
    public Task<ListJobsResponse> ListJobs(ListJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs"),
            [],
            [
                new Param("datasetName", request.DatasetName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("projectName", request.ProjectName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobsResponse>(),
            ListJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobsResponse"/> of <see cref="ListJobsError"/> instance.</returns>
    /// <remarks>
    /// Lists all of the DataBrew jobs that are defined.
    /// </remarks>
    public Task<ApiResult<ListJobsResponse, ListJobsError>> ListJobsAsResult(ListJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs"),
            [],
            [
                new Param("datasetName", request.DatasetName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("projectName", request.ProjectName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobsResponse>(),
            ListJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Runs a DataBrew job.
    /// </remarks>
    public Task<StartJobRunResponse> StartJobRun(StartJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{Name}/startJobRun"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartJobRunResponse>(),
            StartJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartJobRunResponse"/> of <see cref="StartJobRunError"/> instance.</returns>
    /// <remarks>
    /// Runs a DataBrew job.
    /// </remarks>
    public Task<ApiResult<StartJobRunResponse, StartJobRunError>> StartJobRunAsResult(StartJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{Name}/startJobRun"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StartJobRunResponse>(),
            StartJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a particular run of a job.
    /// </remarks>
    public Task<StopJobRunResponse> StopJobRun(StopJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/jobs/{Name}/jobRun/{RunId}/stopJobRun"),
            [new TemplateParam("Name", request.Name), new TemplateParam("RunId", request.RunId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopJobRunResponse>(),
            StopJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopJobRunResponse"/> of <see cref="StopJobRunError"/> instance.</returns>
    /// <remarks>
    /// Stops a particular run of a job.
    /// </remarks>
    public Task<ApiResult<StopJobRunResponse, StopJobRunError>> StopJobRunAsResult(StopJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/jobs/{Name}/jobRun/{RunId}/stopJobRun"),
            [new TemplateParam("Name", request.Name), new TemplateParam("RunId", request.RunId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<StopJobRunResponse>(),
            StopJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
