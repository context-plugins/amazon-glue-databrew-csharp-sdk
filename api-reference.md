# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonGlueDatabrewClient](src/AmazonGlueDatabrew/AmazonGlueDatabrewClient.cs)

## Datasets

> Source: [Datasets](src/AmazonGlueDatabrew/Api/Datasets.cs)

<details>
<summary><code>Task&lt;CreateDatasetResponse&gt; CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DataBrew dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.CreateDataset(new CreateDatasetRequest());
    // TODO: Handle 'response' of type CreateDatasetResponse
}
catch (ApiException<CreateDatasetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.CreateDatasetAsResult(new CreateDatasetRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDatasetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatasetRequest](src/AmazonGlueDatabrew/Requests/Datasets/CreateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDatasetResponse](src/AmazonGlueDatabrew/Models/CreateDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateDatasetError](src/AmazonGlueDatabrew/Errors/CreateDatasetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDatasetResponse, CreateDatasetError&gt;&gt; CreateDatasetAsResult(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDatasetResponse&gt; DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a dataset from DataBrew.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DeleteDataset(new DeleteDatasetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteDatasetResponse
}
catch (ApiException<DeleteDatasetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.DeleteDatasetAsResult(new DeleteDatasetRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDatasetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatasetRequest](src/AmazonGlueDatabrew/Requests/Datasets/DeleteDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDatasetResponse](src/AmazonGlueDatabrew/Models/DeleteDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteDatasetError](src/AmazonGlueDatabrew/Errors/DeleteDatasetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDatasetResponse, DeleteDatasetError&gt;&gt; DeleteDatasetAsResult(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDatasetResponse&gt; DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the definition of a specific DataBrew dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DescribeDataset(new DescribeDatasetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DescribeDatasetResponse
}
catch (ApiException<DescribeDatasetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.DescribeDatasetAsResult(new DescribeDatasetRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeDatasetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDatasetRequest](src/AmazonGlueDatabrew/Requests/Datasets/DescribeDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDatasetResponse](src/AmazonGlueDatabrew/Models/DescribeDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeDatasetError](src/AmazonGlueDatabrew/Errors/DescribeDatasetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeDatasetResponse, DescribeDatasetError&gt;&gt; DescribeDatasetAsResult(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetsResponse&gt; ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the DataBrew datasets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.ListDatasets(new ListDatasetsRequest());
    // TODO: Handle 'response' of type ListDatasetsResponse
}
catch (ApiException<ListDatasetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.ListDatasetsAsResult(new ListDatasetsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDatasetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetsRequest](src/AmazonGlueDatabrew/Requests/Datasets/ListDatasetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetsResponse](src/AmazonGlueDatabrew/Models/ListDatasetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListDatasetsError](src/AmazonGlueDatabrew/Errors/ListDatasetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDatasetsResponse, ListDatasetsError&gt;&gt; ListDatasetsAsResult(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDatasetResponse&gt; UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the definition of an existing DataBrew dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.UpdateDataset(new UpdateDatasetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateDatasetResponse
}
catch (ApiException<UpdateDatasetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.UpdateDatasetAsResult(new UpdateDatasetRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDatasetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasetRequest](src/AmazonGlueDatabrew/Requests/Datasets/UpdateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDatasetResponse](src/AmazonGlueDatabrew/Models/UpdateDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasetError](src/AmazonGlueDatabrew/Errors/UpdateDatasetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDatasetResponse, UpdateDatasetError&gt;&gt; UpdateDatasetAsResult(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonGlueDatabrew/Api/Jobs.cs)

<details>
<summary><code>Task&lt;DeleteJobResponse&gt; DeleteJob(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified DataBrew job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DeleteJob(new DeleteJobRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteJobResponse
}
catch (ApiException<DeleteJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.DeleteJobAsResult(new DeleteJobRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteJobRequest](src/AmazonGlueDatabrew/Requests/Jobs/DeleteJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteJobResponse](src/AmazonGlueDatabrew/Models/DeleteJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteJobError](src/AmazonGlueDatabrew/Errors/DeleteJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteJobResponse, DeleteJobError&gt;&gt; DeleteJobAsResult(DeleteJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobResponse&gt; DescribeJob(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the definition of a specific DataBrew job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJob(new DescribeJobRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DescribeJobResponse
}
catch (ApiException<DescribeJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.DescribeJobAsResult(new DescribeJobRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobRequest](src/AmazonGlueDatabrew/Requests/Jobs/DescribeJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobResponse](src/AmazonGlueDatabrew/Models/DescribeJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeJobError](src/AmazonGlueDatabrew/Errors/DescribeJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeJobResponse, DescribeJobError&gt;&gt; DescribeJobAsResult(DescribeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeJobRunResponse&gt; DescribeJobRun(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents one run of a DataBrew job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.DescribeJobRun(new DescribeJobRunRequest
    {
        Name = "some example string",
        RunId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeJobRunResponse
}
catch (ApiException<DescribeJobRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.DescribeJobRunAsResult(new DescribeJobRunRequest
{
    Name = "some example string",
    RunId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeJobRunRequest](src/AmazonGlueDatabrew/Requests/Jobs/DescribeJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeJobRunResponse](src/AmazonGlueDatabrew/Models/DescribeJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeJobRunError](src/AmazonGlueDatabrew/Errors/DescribeJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeJobRunResponse, DescribeJobRunError&gt;&gt; DescribeJobRunAsResult(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobRunsResponse&gt; ListJobRuns(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the previous runs of a particular DataBrew job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobRuns(new ListJobRunsRequest { Name = "some example string" });
    // TODO: Handle 'response' of type ListJobRunsResponse
}
catch (ApiException<ListJobRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListJobRunsAsResult(new ListJobRunsRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobRunsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobRunsRequest](src/AmazonGlueDatabrew/Requests/Jobs/ListJobRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobRunsResponse](src/AmazonGlueDatabrew/Models/ListJobRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListJobRunsError](src/AmazonGlueDatabrew/Errors/ListJobRunsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobRunsResponse, ListJobRunsError&gt;&gt; ListJobRunsAsResult(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResponse&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the DataBrew jobs that are defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest());
    // TODO: Handle 'response' of type ListJobsResponse
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListJobsAsResult(new ListJobsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonGlueDatabrew/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResponse](src/AmazonGlueDatabrew/Models/ListJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonGlueDatabrew/Errors/ListJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobsResponse, ListJobsError&gt;&gt; ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartJobRunResponse&gt; StartJobRun(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Runs a DataBrew job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartJobRun(new StartJobRunRequest { Name = "some example string" });
    // TODO: Handle 'response' of type StartJobRunResponse
}
catch (ApiException<StartJobRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.StartJobRunAsResult(new StartJobRunRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartJobRunRequest](src/AmazonGlueDatabrew/Requests/Jobs/StartJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartJobRunResponse](src/AmazonGlueDatabrew/Models/StartJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[StartJobRunError](src/AmazonGlueDatabrew/Errors/StartJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartJobRunResponse, StartJobRunError&gt;&gt; StartJobRunAsResult(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopJobRunResponse&gt; StopJobRun(StopJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a particular run of a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StopJobRun(new StopJobRunRequest
    {
        Name = "some example string",
        RunId = "some example string",
    });
    // TODO: Handle 'response' of type StopJobRunResponse
}
catch (ApiException<StopJobRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.StopJobRunAsResult(new StopJobRunRequest
{
    Name = "some example string",
    RunId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopJobRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopJobRunRequest](src/AmazonGlueDatabrew/Requests/Jobs/StopJobRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopJobRunResponse](src/AmazonGlueDatabrew/Models/StopJobRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[StopJobRunError](src/AmazonGlueDatabrew/Errors/StopJobRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopJobRunResponse, StopJobRunError&gt;&gt; StopJobRunAsResult(StopJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProfileJobs

> Source: [ProfileJobs](src/AmazonGlueDatabrew/Api/ProfileJobs.cs)

<details>
<summary><code>Task&lt;CreateProfileJobResponse&gt; CreateProfileJob(CreateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new job to analyze a dataset and create its data profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfileJobs.CreateProfileJob(new CreateProfileJobRequest());
    // TODO: Handle 'response' of type CreateProfileJobResponse
}
catch (ApiException<CreateProfileJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProfileJobs.CreateProfileJobAsResult(new CreateProfileJobRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateProfileJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProfileJobRequest](src/AmazonGlueDatabrew/Requests/ProfileJobs/CreateProfileJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProfileJobResponse](src/AmazonGlueDatabrew/Models/CreateProfileJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateProfileJobError](src/AmazonGlueDatabrew/Errors/CreateProfileJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateProfileJobResponse, CreateProfileJobError&gt;&gt; CreateProfileJobAsResult(CreateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProfileJobResponse&gt; UpdateProfileJob(UpdateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the definition of an existing profile job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ProfileJobs.UpdateProfileJob(new UpdateProfileJobRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProfileJobResponse
}
catch (ApiException<UpdateProfileJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProfileJobs.UpdateProfileJobAsResult(new UpdateProfileJobRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateProfileJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProfileJobRequest](src/AmazonGlueDatabrew/Requests/ProfileJobs/UpdateProfileJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProfileJobResponse](src/AmazonGlueDatabrew/Models/UpdateProfileJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateProfileJobError](src/AmazonGlueDatabrew/Errors/UpdateProfileJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateProfileJobResponse, UpdateProfileJobError&gt;&gt; UpdateProfileJobAsResult(UpdateProfileJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Projects

> Source: [Projects](src/AmazonGlueDatabrew/Api/Projects.cs)

<details>
<summary><code>Task&lt;CreateProjectResponse&gt; CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DataBrew project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.CreateProject(new CreateProjectRequest());
    // TODO: Handle 'response' of type CreateProjectResponse
}
catch (ApiException<CreateProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.CreateProjectAsResult(new CreateProjectRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectRequest](src/AmazonGlueDatabrew/Requests/Projects/CreateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProjectResponse](src/AmazonGlueDatabrew/Models/CreateProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateProjectError](src/AmazonGlueDatabrew/Errors/CreateProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateProjectResponse, CreateProjectError&gt;&gt; CreateProjectAsResult(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteProjectResponse&gt; DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing DataBrew project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.DeleteProject(new DeleteProjectRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteProjectResponse
}
catch (ApiException<DeleteProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.DeleteProjectAsResult(new DeleteProjectRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectRequest](src/AmazonGlueDatabrew/Requests/Projects/DeleteProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteProjectResponse](src/AmazonGlueDatabrew/Models/DeleteProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectError](src/AmazonGlueDatabrew/Errors/DeleteProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteProjectResponse, DeleteProjectError&gt;&gt; DeleteProjectAsResult(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeProjectResponse&gt; DescribeProject(DescribeProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the definition of a specific DataBrew project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.DescribeProject(new DescribeProjectRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DescribeProjectResponse
}
catch (ApiException<DescribeProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.DescribeProjectAsResult(new DescribeProjectRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProjectRequest](src/AmazonGlueDatabrew/Requests/Projects/DescribeProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeProjectResponse](src/AmazonGlueDatabrew/Models/DescribeProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeProjectError](src/AmazonGlueDatabrew/Errors/DescribeProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeProjectResponse, DescribeProjectError&gt;&gt; DescribeProjectAsResult(DescribeProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectsResponse&gt; ListProjects(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the DataBrew projects that are defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListProjects(new ListProjectsRequest());
    // TODO: Handle 'response' of type ListProjectsResponse
}
catch (ApiException<ListProjectsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.ListProjectsAsResult(new ListProjectsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListProjectsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectsRequest](src/AmazonGlueDatabrew/Requests/Projects/ListProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectsResponse](src/AmazonGlueDatabrew/Models/ListProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListProjectsError](src/AmazonGlueDatabrew/Errors/ListProjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListProjectsResponse, ListProjectsError&gt;&gt; ListProjectsAsResult(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SendProjectSessionActionResponse&gt; SendProjectSessionAction(SendProjectSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs a recipe step within an interactive DataBrew session that's currently open.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.SendProjectSessionAction(new SendProjectSessionActionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type SendProjectSessionActionResponse
}
catch (ApiException<SendProjectSessionActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.SendProjectSessionActionAsResult(new SendProjectSessionActionRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SendProjectSessionActionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendProjectSessionActionRequest](src/AmazonGlueDatabrew/Requests/Projects/SendProjectSessionActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SendProjectSessionActionResponse](src/AmazonGlueDatabrew/Models/SendProjectSessionActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[SendProjectSessionActionError](src/AmazonGlueDatabrew/Errors/SendProjectSessionActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SendProjectSessionActionResponse, SendProjectSessionActionError&gt;&gt; SendProjectSessionActionAsResult(SendProjectSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartProjectSessionResponse&gt; StartProjectSession(StartProjectSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an interactive session, enabling you to manipulate data in a DataBrew project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.StartProjectSession(new StartProjectSessionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type StartProjectSessionResponse
}
catch (ApiException<StartProjectSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.StartProjectSessionAsResult(new StartProjectSessionRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartProjectSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartProjectSessionRequest](src/AmazonGlueDatabrew/Requests/Projects/StartProjectSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartProjectSessionResponse](src/AmazonGlueDatabrew/Models/StartProjectSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[StartProjectSessionError](src/AmazonGlueDatabrew/Errors/StartProjectSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartProjectSessionResponse, StartProjectSessionError&gt;&gt; StartProjectSessionAsResult(StartProjectSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProjectResponse&gt; UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the definition of an existing DataBrew project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.UpdateProject(new UpdateProjectRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateProjectResponse
}
catch (ApiException<UpdateProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.UpdateProjectAsResult(new UpdateProjectRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectRequest](src/AmazonGlueDatabrew/Requests/Projects/UpdateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProjectResponse](src/AmazonGlueDatabrew/Models/UpdateProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateProjectError](src/AmazonGlueDatabrew/Errors/UpdateProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateProjectResponse, UpdateProjectError&gt;&gt; UpdateProjectAsResult(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecipeJobs

> Source: [RecipeJobs](src/AmazonGlueDatabrew/Api/RecipeJobs.cs)

<details>
<summary><code>Task&lt;CreateRecipeJobResponse&gt; CreateRecipeJob(CreateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new job to transform input data, using steps defined in an existing Glue DataBrew recipe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecipeJobs.CreateRecipeJob(new CreateRecipeJobRequest());
    // TODO: Handle 'response' of type CreateRecipeJobResponse
}
catch (ApiException<CreateRecipeJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecipeJobs.CreateRecipeJobAsResult(new CreateRecipeJobRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRecipeJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRecipeJobRequest](src/AmazonGlueDatabrew/Requests/RecipeJobs/CreateRecipeJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRecipeJobResponse](src/AmazonGlueDatabrew/Models/CreateRecipeJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateRecipeJobError](src/AmazonGlueDatabrew/Errors/CreateRecipeJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRecipeJobResponse, CreateRecipeJobError&gt;&gt; CreateRecipeJobAsResult(CreateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRecipeJobResponse&gt; UpdateRecipeJob(UpdateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the definition of an existing DataBrew recipe job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecipeJobs.UpdateRecipeJob(new UpdateRecipeJobRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateRecipeJobResponse
}
catch (ApiException<UpdateRecipeJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecipeJobs.UpdateRecipeJobAsResult(new UpdateRecipeJobRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRecipeJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRecipeJobRequest](src/AmazonGlueDatabrew/Requests/RecipeJobs/UpdateRecipeJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRecipeJobResponse](src/AmazonGlueDatabrew/Models/UpdateRecipeJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateRecipeJobError](src/AmazonGlueDatabrew/Errors/UpdateRecipeJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRecipeJobResponse, UpdateRecipeJobError&gt;&gt; UpdateRecipeJobAsResult(UpdateRecipeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Recipes

> Source: [Recipes](src/AmazonGlueDatabrew/Api/Recipes.cs)

<details>
<summary><code>Task&lt;BatchDeleteRecipeVersionResponse&gt; BatchDeleteRecipeVersion(BatchDeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or more versions of a recipe at a time. The entire request will be rejected if: The recipe does not exist. There is an invalid version identifier in the list of versions. The version list is empty. The version list size exceeds 50. The version list contains duplicate entries. The request will complete successfully, but with partial failures, if: A version does not exist. A version is being used by a job. You specify LATEST_WORKING, but it's being used by a project. The version fails to be deleted. The LATEST_WORKING version will only be deleted if the recipe has no other versions. If you try to delete LATEST_WORKING while other versions exist (or if they can't be deleted), then LATEST_WORKING will be listed as partial failure in the response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.BatchDeleteRecipeVersion(new BatchDeleteRecipeVersionRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type BatchDeleteRecipeVersionResponse
}
catch (ApiException<BatchDeleteRecipeVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.BatchDeleteRecipeVersionAsResult(new BatchDeleteRecipeVersionRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDeleteRecipeVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteRecipeVersionRequest](src/AmazonGlueDatabrew/Requests/Recipes/BatchDeleteRecipeVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteRecipeVersionResponse](src/AmazonGlueDatabrew/Models/BatchDeleteRecipeVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteRecipeVersionError](src/AmazonGlueDatabrew/Errors/BatchDeleteRecipeVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDeleteRecipeVersionResponse, BatchDeleteRecipeVersionError&gt;&gt; BatchDeleteRecipeVersionAsResult(BatchDeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRecipeResponse&gt; CreateRecipe(CreateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new DataBrew recipe.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.CreateRecipe(new CreateRecipeRequest());
    // TODO: Handle 'response' of type CreateRecipeResponse
}
catch (ApiException<CreateRecipeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.CreateRecipeAsResult(new CreateRecipeRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRecipeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRecipeRequest](src/AmazonGlueDatabrew/Requests/Recipes/CreateRecipeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRecipeResponse](src/AmazonGlueDatabrew/Models/CreateRecipeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateRecipeError](src/AmazonGlueDatabrew/Errors/CreateRecipeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRecipeResponse, CreateRecipeError&gt;&gt; CreateRecipeAsResult(CreateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRecipeVersionResponse&gt; DeleteRecipeVersion(DeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single version of a DataBrew recipe.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.DeleteRecipeVersion(new DeleteRecipeVersionRequest
    {
        Name = "some example string",
        RecipeVersion = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRecipeVersionResponse
}
catch (ApiException<DeleteRecipeVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.DeleteRecipeVersionAsResult(new DeleteRecipeVersionRequest
{
    Name = "some example string",
    RecipeVersion = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteRecipeVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecipeVersionRequest](src/AmazonGlueDatabrew/Requests/Recipes/DeleteRecipeVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRecipeVersionResponse](src/AmazonGlueDatabrew/Models/DeleteRecipeVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteRecipeVersionError](src/AmazonGlueDatabrew/Errors/DeleteRecipeVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteRecipeVersionResponse, DeleteRecipeVersionError&gt;&gt; DeleteRecipeVersionAsResult(DeleteRecipeVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeRecipeResponse&gt; DescribeRecipe(DescribeRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the definition of a specific DataBrew recipe corresponding to a particular version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.DescribeRecipe(new DescribeRecipeRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DescribeRecipeResponse
}
catch (ApiException<DescribeRecipeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.DescribeRecipeAsResult(new DescribeRecipeRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeRecipeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRecipeRequest](src/AmazonGlueDatabrew/Requests/Recipes/DescribeRecipeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeRecipeResponse](src/AmazonGlueDatabrew/Models/DescribeRecipeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeRecipeError](src/AmazonGlueDatabrew/Errors/DescribeRecipeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeRecipeResponse, DescribeRecipeError&gt;&gt; DescribeRecipeAsResult(DescribeRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRecipesResponse&gt; ListRecipes(ListRecipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the DataBrew recipes that are defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.ListRecipes(new ListRecipesRequest());
    // TODO: Handle 'response' of type ListRecipesResponse
}
catch (ApiException<ListRecipesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.ListRecipesAsResult(new ListRecipesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRecipesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecipesRequest](src/AmazonGlueDatabrew/Requests/Recipes/ListRecipesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRecipesResponse](src/AmazonGlueDatabrew/Models/ListRecipesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListRecipesError](src/AmazonGlueDatabrew/Errors/ListRecipesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRecipesResponse, ListRecipesError&gt;&gt; ListRecipesAsResult(ListRecipesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PublishRecipeResponse&gt; PublishRecipe(PublishRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes a new version of a DataBrew recipe.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.PublishRecipe(new PublishRecipeRequest { Name = "some example string" });
    // TODO: Handle 'response' of type PublishRecipeResponse
}
catch (ApiException<PublishRecipeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.PublishRecipeAsResult(new PublishRecipeRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PublishRecipeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublishRecipeRequest](src/AmazonGlueDatabrew/Requests/Recipes/PublishRecipeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PublishRecipeResponse](src/AmazonGlueDatabrew/Models/PublishRecipeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[PublishRecipeError](src/AmazonGlueDatabrew/Errors/PublishRecipeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PublishRecipeResponse, PublishRecipeError&gt;&gt; PublishRecipeAsResult(PublishRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRecipeResponse&gt; UpdateRecipe(UpdateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the definition of the LATEST_WORKING version of a DataBrew recipe.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipes.UpdateRecipe(new UpdateRecipeRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateRecipeResponse
}
catch (ApiException<UpdateRecipeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipes.UpdateRecipeAsResult(new UpdateRecipeRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRecipeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRecipeRequest](src/AmazonGlueDatabrew/Requests/Recipes/UpdateRecipeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRecipeResponse](src/AmazonGlueDatabrew/Models/UpdateRecipeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateRecipeError](src/AmazonGlueDatabrew/Errors/UpdateRecipeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRecipeResponse, UpdateRecipeError&gt;&gt; UpdateRecipeAsResult(UpdateRecipeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Recipeversions

> Source: [Recipeversions](src/AmazonGlueDatabrew/Api/Recipeversions.cs)

<details>
<summary><code>Task&lt;DeleteRecipeVersionResponse&gt; DeleteRecipeVersion2(DeleteRecipeVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a single version of a DataBrew recipe.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipeversions.DeleteRecipeVersion2(new DeleteRecipeVersion2Request
    {
        Name = "some example string",
        RecipeVersion = "some example string",
    });
    // TODO: Handle 'response' of type DeleteRecipeVersionResponse
}
catch (ApiException<DeleteRecipeVersion2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipeversions.DeleteRecipeVersion2AsResult(new DeleteRecipeVersion2Request
{
    Name = "some example string",
    RecipeVersion = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteRecipeVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecipeVersion2Request](src/AmazonGlueDatabrew/Requests/Recipeversions/DeleteRecipeVersion2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRecipeVersionResponse](src/AmazonGlueDatabrew/Models/DeleteRecipeVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteRecipeVersion2Error](src/AmazonGlueDatabrew/Errors/DeleteRecipeVersion2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteRecipeVersionResponse, DeleteRecipeVersion2Error&gt;&gt; DeleteRecipeVersion2AsResult(DeleteRecipeVersion2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRecipeVersionsResponse&gt; ListRecipeVersions(ListRecipeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the versions of a particular DataBrew recipe, except for LATEST_WORKING.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Recipeversions.ListRecipeVersions(new ListRecipeVersionsRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type ListRecipeVersionsResponse
}
catch (ApiException<ListRecipeVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Recipeversions.ListRecipeVersionsAsResult(new ListRecipeVersionsRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRecipeVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecipeVersionsRequest](src/AmazonGlueDatabrew/Requests/Recipeversions/ListRecipeVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRecipeVersionsResponse](src/AmazonGlueDatabrew/Models/ListRecipeVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListRecipeVersionsError](src/AmazonGlueDatabrew/Errors/ListRecipeVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRecipeVersionsResponse, ListRecipeVersionsError&gt;&gt; ListRecipeVersionsAsResult(ListRecipeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rulesets

> Source: [Rulesets](src/AmazonGlueDatabrew/Api/Rulesets.cs)

<details>
<summary><code>Task&lt;CreateRulesetResponse&gt; CreateRuleset(CreateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new ruleset that can be used in a profile job to validate the data quality of a dataset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rulesets.CreateRuleset(new CreateRulesetRequest());
    // TODO: Handle 'response' of type CreateRulesetResponse
}
catch (ApiException<CreateRulesetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Rulesets.CreateRulesetAsResult(new CreateRulesetRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRulesetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRulesetRequest](src/AmazonGlueDatabrew/Requests/Rulesets/CreateRulesetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRulesetResponse](src/AmazonGlueDatabrew/Models/CreateRulesetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateRulesetError](src/AmazonGlueDatabrew/Errors/CreateRulesetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRulesetResponse, CreateRulesetError&gt;&gt; CreateRulesetAsResult(CreateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteRulesetResponse&gt; DeleteRuleset(DeleteRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a ruleset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rulesets.DeleteRuleset(new DeleteRulesetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteRulesetResponse
}
catch (ApiException<DeleteRulesetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Rulesets.DeleteRulesetAsResult(new DeleteRulesetRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteRulesetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRulesetRequest](src/AmazonGlueDatabrew/Requests/Rulesets/DeleteRulesetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteRulesetResponse](src/AmazonGlueDatabrew/Models/DeleteRulesetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteRulesetError](src/AmazonGlueDatabrew/Errors/DeleteRulesetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteRulesetResponse, DeleteRulesetError&gt;&gt; DeleteRulesetAsResult(DeleteRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeRulesetResponse&gt; DescribeRuleset(DescribeRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about the ruleset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rulesets.DescribeRuleset(new DescribeRulesetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DescribeRulesetResponse
}
catch (ApiException<DescribeRulesetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Rulesets.DescribeRulesetAsResult(new DescribeRulesetRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeRulesetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRulesetRequest](src/AmazonGlueDatabrew/Requests/Rulesets/DescribeRulesetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeRulesetResponse](src/AmazonGlueDatabrew/Models/DescribeRulesetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeRulesetError](src/AmazonGlueDatabrew/Errors/DescribeRulesetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeRulesetResponse, DescribeRulesetError&gt;&gt; DescribeRulesetAsResult(DescribeRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRulesetsResponse&gt; ListRulesets(ListRulesetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all rulesets available in the current account or rulesets associated with a specific resource (dataset).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rulesets.ListRulesets(new ListRulesetsRequest());
    // TODO: Handle 'response' of type ListRulesetsResponse
}
catch (ApiException<ListRulesetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Rulesets.ListRulesetsAsResult(new ListRulesetsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRulesetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRulesetsRequest](src/AmazonGlueDatabrew/Requests/Rulesets/ListRulesetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRulesetsResponse](src/AmazonGlueDatabrew/Models/ListRulesetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListRulesetsError](src/AmazonGlueDatabrew/Errors/ListRulesetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRulesetsResponse, ListRulesetsError&gt;&gt; ListRulesetsAsResult(ListRulesetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRulesetResponse&gt; UpdateRuleset(UpdateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates specified ruleset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Rulesets.UpdateRuleset(new UpdateRulesetRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateRulesetResponse
}
catch (ApiException<UpdateRulesetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Rulesets.UpdateRulesetAsResult(new UpdateRulesetRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRulesetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRulesetRequest](src/AmazonGlueDatabrew/Requests/Rulesets/UpdateRulesetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRulesetResponse](src/AmazonGlueDatabrew/Models/UpdateRulesetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateRulesetError](src/AmazonGlueDatabrew/Errors/UpdateRulesetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRulesetResponse, UpdateRulesetError&gt;&gt; UpdateRulesetAsResult(UpdateRulesetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Schedules

> Source: [Schedules](src/AmazonGlueDatabrew/Api/Schedules.cs)

<details>
<summary><code>Task&lt;CreateScheduleResponse&gt; CreateSchedule(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new schedule for one or more DataBrew jobs. Jobs can be run at a specific date and time, or at regular intervals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.CreateSchedule(new CreateScheduleRequest());
    // TODO: Handle 'response' of type CreateScheduleResponse
}
catch (ApiException<CreateScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.CreateScheduleAsResult(new CreateScheduleRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduleRequest](src/AmazonGlueDatabrew/Requests/Schedules/CreateScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateScheduleResponse](src/AmazonGlueDatabrew/Models/CreateScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[CreateScheduleError](src/AmazonGlueDatabrew/Errors/CreateScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateScheduleResponse, CreateScheduleError&gt;&gt; CreateScheduleAsResult(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteScheduleResponse&gt; DeleteSchedule(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified DataBrew schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.DeleteSchedule(new DeleteScheduleRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteScheduleResponse
}
catch (ApiException<DeleteScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.DeleteScheduleAsResult(new DeleteScheduleRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduleRequest](src/AmazonGlueDatabrew/Requests/Schedules/DeleteScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteScheduleResponse](src/AmazonGlueDatabrew/Models/DeleteScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduleError](src/AmazonGlueDatabrew/Errors/DeleteScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteScheduleResponse, DeleteScheduleError&gt;&gt; DeleteScheduleAsResult(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeScheduleResponse&gt; DescribeSchedule(DescribeScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the definition of a specific DataBrew schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.DescribeSchedule(new DescribeScheduleRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DescribeScheduleResponse
}
catch (ApiException<DescribeScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.DescribeScheduleAsResult(new DescribeScheduleRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScheduleRequest](src/AmazonGlueDatabrew/Requests/Schedules/DescribeScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeScheduleResponse](src/AmazonGlueDatabrew/Models/DescribeScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[DescribeScheduleError](src/AmazonGlueDatabrew/Errors/DescribeScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeScheduleResponse, DescribeScheduleError&gt;&gt; DescribeScheduleAsResult(DescribeScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSchedulesResponse&gt; ListSchedules(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the DataBrew schedules that are defined.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.ListSchedules(new ListSchedulesRequest());
    // TODO: Handle 'response' of type ListSchedulesResponse
}
catch (ApiException<ListSchedulesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.ListSchedulesAsResult(new ListSchedulesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSchedulesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSchedulesRequest](src/AmazonGlueDatabrew/Requests/Schedules/ListSchedulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSchedulesResponse](src/AmazonGlueDatabrew/Models/ListSchedulesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListSchedulesError](src/AmazonGlueDatabrew/Errors/ListSchedulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSchedulesResponse, ListSchedulesError&gt;&gt; ListSchedulesAsResult(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScheduleResponse&gt; UpdateSchedule(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the definition of an existing DataBrew schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.UpdateSchedule(new UpdateScheduleRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateScheduleResponse
}
catch (ApiException<UpdateScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.UpdateScheduleAsResult(new UpdateScheduleRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduleRequest](src/AmazonGlueDatabrew/Requests/Schedules/UpdateScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScheduleResponse](src/AmazonGlueDatabrew/Models/UpdateScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduleError](src/AmazonGlueDatabrew/Errors/UpdateScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateScheduleResponse, UpdateScheduleError&gt;&gt; UpdateScheduleAsResult(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonGlueDatabrew/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the tags for a DataBrew resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonGlueDatabrew/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonGlueDatabrew/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonGlueDatabrew/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds metadata tags to a DataBrew resource, such as a dataset, project, recipe, job, or schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonGlueDatabrew/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonGlueDatabrew/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes metadata tags from a DataBrew resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonGlueDatabrew/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonGlueDatabrew/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonGlueDatabrew/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

