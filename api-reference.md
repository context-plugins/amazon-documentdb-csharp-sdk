# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDocumentdbClient](src/AmazonDocumentdb/AmazonDocumentdbClient.cs)

## AmazonDocumentdbApi

> Source: [AmazonDocumentdbApi](src/AmazonDocumentdb/Api/AmazonDocumentdbApi.cs)

<details>
<summary><code>Task CreateDbCluster(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon DocumentDB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDocumentdbApi.CreateDbCluster(new CreateDbClusterRequest
    {
        Body = new ActionCreateDbClusterRequest
        {
            DbClusterIdentifier = "some example string",
            Engine = "some example string",
        },
    });
}
catch (ApiException<CreateDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonDocumentdbApi.CreateDbClusterAsResult(new CreateDbClusterRequest
{
    Body = new ActionCreateDbClusterRequest
    {
        DbClusterIdentifier = "some example string",
        Engine = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterRequest](src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/CreateDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateDbClusterError](src/AmazonDocumentdb/Errors/CreateDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbClusterError&gt;&gt; CreateDbClusterAsResult(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDbInstance(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDocumentdbApi.CreateDbInstance(new CreateDbInstanceRequest
    {
        Body = new ActionCreateDbInstanceRequest
        {
            DbInstanceIdentifier = "some example string",
            DbInstanceClass = "some example string",
            Engine = "some example string",
            DbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<CreateDbInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonDocumentdbApi.CreateDbInstanceAsResult(new CreateDbInstanceRequest
{
    Body = new ActionCreateDbInstanceRequest
    {
        DbInstanceIdentifier = "some example string",
        DbInstanceClass = "some example string",
        Engine = "some example string",
        DbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbInstanceRequest](src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/CreateDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateDbInstanceError](src/AmazonDocumentdb/Errors/CreateDbInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbInstanceError&gt;&gt; CreateDbInstanceAsResult(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbCluster(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned cluster. When you delete a cluster, all automated backups for that cluster are deleted and can't be recovered. Manual DB cluster snapshots of the specified cluster are not deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDocumentdbApi.DeleteDbCluster(new DeleteDbClusterRequest
    {
        Body = new ActionDeleteDbClusterRequest { DbClusterIdentifier = "some example string" },
    });
}
catch (ApiException<DeleteDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonDocumentdbApi.DeleteDbClusterAsResult(new DeleteDbClusterRequest
{
    Body = new ActionDeleteDbClusterRequest { DbClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterRequest](src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/DeleteDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteDbClusterError](src/AmazonDocumentdb/Errors/DeleteDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbClusterError&gt;&gt; DeleteDbClusterAsResult(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusters(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned Amazon DocumentDB clusters. This API operation supports pagination. For certain management features such as cluster and instance lifecycle management, Amazon DocumentDB leverages operational technology that is shared with Amazon RDS and Amazon Neptune. Use the filterName=engine,Values=docdb filter parameter to return only Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDocumentdbApi.DescribeDbClusters(new DescribeDbClustersRequest
    {
        Body = new ActionDescribeDbClustersRequest(),
    });
}
catch (ApiException<DescribeDbClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonDocumentdbApi.DescribeDbClustersAsResult(new DescribeDbClustersRequest
{
    Body = new ActionDescribeDbClustersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClustersRequest](src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/DescribeDbClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClustersError](src/AmazonDocumentdb/Errors/DescribeDbClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClustersError&gt;&gt; DescribeDbClustersAsResult(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbInstances(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned Amazon DocumentDB instances. This API supports pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDocumentdbApi.DescribeDbInstances(new DescribeDbInstancesRequest
    {
        Body = new ActionDescribeDbInstancesRequest(),
    });
}
catch (ApiException<DescribeDbInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonDocumentdbApi.DescribeDbInstancesAsResult(new DescribeDbInstancesRequest
{
    Body = new ActionDescribeDbInstancesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbInstancesRequest](src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/DescribeDbInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbInstancesError](src/AmazonDocumentdb/Errors/DescribeDbInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbInstancesError&gt;&gt; DescribeDbInstancesAsResult(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClusterApi

> Source: [ClusterApi](src/AmazonDocumentdb/Api/ClusterApi.cs)

<details>
<summary><code>Task&lt;CreateClusterOutput&gt; CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon DocumentDB elastic cluster and returns its cluster structure.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterApi.CreateCluster(new CreateClusterRequest());
    // TODO: Handle 'response' of type CreateClusterOutput
}
catch (ApiException<CreateClusterError> ex)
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
var result = await client.ClusterApi.CreateClusterAsResult(new CreateClusterRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateClusterOutput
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

<code>[CreateClusterRequest](src/AmazonDocumentdb/Requests/ClusterApi/CreateClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateClusterOutput](src/AmazonDocumentdb/Models/CreateClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonDocumentdb/Errors/CreateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateClusterOutput, CreateClusterError&gt;&gt; CreateClusterAsResult(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteClusterOutput&gt; DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an elastic cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterApi.DeleteCluster(new DeleteClusterRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteClusterOutput
}
catch (ApiException<DeleteClusterError> ex)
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
var result = await client.ClusterApi.DeleteClusterAsResult(new DeleteClusterRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteClusterOutput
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

<code>[DeleteClusterRequest](src/AmazonDocumentdb/Requests/ClusterApi/DeleteClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteClusterOutput](src/AmazonDocumentdb/Models/DeleteClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonDocumentdb/Errors/DeleteClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteClusterOutput, DeleteClusterError&gt;&gt; DeleteClusterAsResult(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClusterOutput&gt; GetCluster(GetClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific elastic cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterApi.GetCluster(new GetClusterRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type GetClusterOutput
}
catch (ApiException<GetClusterError> ex)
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
var result = await client.ClusterApi.GetClusterAsResult(new GetClusterRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetClusterOutput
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

<code>[GetClusterRequest](src/AmazonDocumentdb/Requests/ClusterApi/GetClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClusterOutput](src/AmazonDocumentdb/Models/GetClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[GetClusterError](src/AmazonDocumentdb/Errors/GetClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetClusterOutput, GetClusterError&gt;&gt; GetClusterAsResult(GetClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClustersOutput&gt; ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned Amazon DocumentDB elastic clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterApi.ListClusters(new ListClustersRequest());
    // TODO: Handle 'response' of type ListClustersOutput
}
catch (ApiException<ListClustersError> ex)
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
var result = await client.ClusterApi.ListClustersAsResult(new ListClustersRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClustersOutput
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

<code>[ListClustersRequest](src/AmazonDocumentdb/Requests/ClusterApi/ListClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClustersOutput](src/AmazonDocumentdb/Models/ListClustersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListClustersError](src/AmazonDocumentdb/Errors/ListClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClustersOutput, ListClustersError&gt;&gt; ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterOutput&gt; UpdateCluster(UpdateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an elastic cluster. This includes updating admin-username/password, upgrading the API version, and setting up a backup window and maintenance window

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterApi.UpdateCluster(new UpdateClusterRequest
    {
        ClusterArn = "some example string",
    });
    // TODO: Handle 'response' of type UpdateClusterOutput
}
catch (ApiException<UpdateClusterError> ex)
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
var result = await client.ClusterApi.UpdateClusterAsResult(new UpdateClusterRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateClusterOutput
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

<code>[UpdateClusterRequest](src/AmazonDocumentdb/Requests/ClusterApi/UpdateClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterOutput](src/AmazonDocumentdb/Models/UpdateClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterError](src/AmazonDocumentdb/Errors/UpdateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateClusterOutput, UpdateClusterError&gt;&gt; UpdateClusterAsResult(UpdateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ClusterSnapshotApi

> Source: [ClusterSnapshotApi](src/AmazonDocumentdb/Api/ClusterSnapshotApi.cs)

<details>
<summary><code>Task&lt;CreateClusterSnapshotOutput&gt; CreateClusterSnapshot(CreateClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a snapshot of an elastic cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterSnapshotApi.CreateClusterSnapshot(new CreateClusterSnapshotRequest());
    // TODO: Handle 'response' of type CreateClusterSnapshotOutput
}
catch (ApiException<CreateClusterSnapshotError> ex)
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
var result = await client.ClusterSnapshotApi.CreateClusterSnapshotAsResult(new CreateClusterSnapshotRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateClusterSnapshotOutput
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

<code>[CreateClusterSnapshotRequest](src/AmazonDocumentdb/Requests/ClusterSnapshotApi/CreateClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateClusterSnapshotOutput](src/AmazonDocumentdb/Models/CreateClusterSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateClusterSnapshotError](src/AmazonDocumentdb/Errors/CreateClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateClusterSnapshotOutput, CreateClusterSnapshotError&gt;&gt; CreateClusterSnapshotAsResult(CreateClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteClusterSnapshotOutput&gt; DeleteClusterSnapshot(DeleteClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an elastic cluster snapshot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterSnapshotApi.DeleteClusterSnapshot(new DeleteClusterSnapshotRequest
    {
        SnapshotArn = "some example string",
    });
    // TODO: Handle 'response' of type DeleteClusterSnapshotOutput
}
catch (ApiException<DeleteClusterSnapshotError> ex)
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
var result = await client.ClusterSnapshotApi.DeleteClusterSnapshotAsResult(new DeleteClusterSnapshotRequest
{
    SnapshotArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteClusterSnapshotOutput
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

<code>[DeleteClusterSnapshotRequest](src/AmazonDocumentdb/Requests/ClusterSnapshotApi/DeleteClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteClusterSnapshotOutput](src/AmazonDocumentdb/Models/DeleteClusterSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterSnapshotError](src/AmazonDocumentdb/Errors/DeleteClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteClusterSnapshotOutput, DeleteClusterSnapshotError&gt;&gt; DeleteClusterSnapshotAsResult(DeleteClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClusterSnapshotOutput&gt; GetClusterSnapshot(GetClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific elastic cluster snapshot

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterSnapshotApi.GetClusterSnapshot(new GetClusterSnapshotRequest
    {
        SnapshotArn = "some example string",
    });
    // TODO: Handle 'response' of type GetClusterSnapshotOutput
}
catch (ApiException<GetClusterSnapshotError> ex)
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
var result = await client.ClusterSnapshotApi.GetClusterSnapshotAsResult(new GetClusterSnapshotRequest
{
    SnapshotArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetClusterSnapshotOutput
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

<code>[GetClusterSnapshotRequest](src/AmazonDocumentdb/Requests/ClusterSnapshotApi/GetClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClusterSnapshotOutput](src/AmazonDocumentdb/Models/GetClusterSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[GetClusterSnapshotError](src/AmazonDocumentdb/Errors/GetClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetClusterSnapshotOutput, GetClusterSnapshotError&gt;&gt; GetClusterSnapshotAsResult(GetClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClusterSnapshotsOutput&gt; ListClusterSnapshots(ListClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about snapshots for a specified elastic cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ClusterSnapshotApi.ListClusterSnapshots(new ListClusterSnapshotsRequest());
    // TODO: Handle 'response' of type ListClusterSnapshotsOutput
}
catch (ApiException<ListClusterSnapshotsError> ex)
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
var result = await client.ClusterSnapshotApi.ListClusterSnapshotsAsResult(new ListClusterSnapshotsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClusterSnapshotsOutput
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

<code>[ListClusterSnapshotsRequest](src/AmazonDocumentdb/Requests/ClusterSnapshotApi/ListClusterSnapshotsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClusterSnapshotsOutput](src/AmazonDocumentdb/Models/ListClusterSnapshotsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListClusterSnapshotsError](src/AmazonDocumentdb/Errors/ListClusterSnapshotsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClusterSnapshotsOutput, ListClusterSnapshotsError&gt;&gt; ListClusterSnapshotsAsResult(ListClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterApi

> Source: [DbClusterApi](src/AmazonDocumentdb/Api/DbClusterApi.cs)

<details>
<summary><code>Task CreateDbCluster2(CreateDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon DocumentDB cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.CreateDbCluster2(new CreateDbCluster2Request
    {
        Body = new ActionCreateDbClusterRequest
        {
            DbClusterIdentifier = "some example string",
            Engine = "some example string",
        },
    });
}
catch (ApiException<CreateDbCluster2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.CreateDbCluster2AsResult(new CreateDbCluster2Request
{
    Body = new ActionCreateDbClusterRequest
    {
        DbClusterIdentifier = "some example string",
        Engine = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbCluster2Request](src/AmazonDocumentdb/Requests/DbClusterApi/CreateDbCluster2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateDbCluster2Error](src/AmazonDocumentdb/Errors/CreateDbCluster2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbCluster2Error&gt;&gt; CreateDbCluster2AsResult(CreateDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbCluster2(DeleteDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned cluster. When you delete a cluster, all automated backups for that cluster are deleted and can't be recovered. Manual DB cluster snapshots of the specified cluster are not deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.DeleteDbCluster2(new DeleteDbCluster2Request
    {
        Body = new ActionDeleteDbClusterRequest { DbClusterIdentifier = "some example string" },
    });
}
catch (ApiException<DeleteDbCluster2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.DeleteDbCluster2AsResult(new DeleteDbCluster2Request
{
    Body = new ActionDeleteDbClusterRequest { DbClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbCluster2Request](src/AmazonDocumentdb/Requests/DbClusterApi/DeleteDbCluster2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteDbCluster2Error](src/AmazonDocumentdb/Errors/DeleteDbCluster2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbCluster2Error&gt;&gt; DeleteDbCluster2AsResult(DeleteDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusters2(DescribeDbClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned Amazon DocumentDB clusters. This API operation supports pagination. For certain management features such as cluster and instance lifecycle management, Amazon DocumentDB leverages operational technology that is shared with Amazon RDS and Amazon Neptune. Use the filterName=engine,Values=docdb filter parameter to return only Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.DescribeDbClusters2(new DescribeDbClusters2Request
    {
        Body = new ActionDescribeDbClustersRequest(),
    });
}
catch (ApiException<DescribeDbClusters2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.DescribeDbClusters2AsResult(new DescribeDbClusters2Request
{
    Body = new ActionDescribeDbClustersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusters2Request](src/AmazonDocumentdb/Requests/DbClusterApi/DescribeDbClusters2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusters2Error](src/AmazonDocumentdb/Errors/DescribeDbClusters2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusters2Error&gt;&gt; DescribeDbClusters2AsResult(DescribeDbClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbCluster(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies a setting for an Amazon DocumentDB cluster. You can change one or more database configuration parameters by specifying these parameters and the new values in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.ModifyDbCluster(new ModifyDbClusterRequest
    {
        Body = new ActionModifyDbClusterRequest { DbClusterIdentifier = "some example string" },
    });
}
catch (ApiException<ModifyDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.ModifyDbClusterAsResult(new ModifyDbClusterRequest
{
    Body = new ActionModifyDbClusterRequest { DbClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterRequest](src/AmazonDocumentdb/Requests/DbClusterApi/ModifyDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyDbClusterError](src/AmazonDocumentdb/Errors/ModifyDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbClusterError&gt;&gt; ModifyDbClusterAsResult(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreDbClusterFromSnapshot(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new cluster from a snapshot or cluster snapshot. If a snapshot is specified, the target cluster is created from the source DB snapshot with a default configuration and default security group. If a cluster snapshot is specified, the target cluster is created from the source cluster restore point with the same configuration as the original source DB cluster, except that the new cluster is created with the default security group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.RestoreDbClusterFromSnapshot(new RestoreDbClusterFromSnapshotRequest
    {
        Body = new ActionRestoreDbClusterFromSnapshotRequest
        {
            DbClusterIdentifier = "some example string",
            SnapshotIdentifier = "some example string",
            Engine = "some example string",
        },
    });
}
catch (ApiException<RestoreDbClusterFromSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.RestoreDbClusterFromSnapshotAsResult(new RestoreDbClusterFromSnapshotRequest
{
    Body = new ActionRestoreDbClusterFromSnapshotRequest
    {
        DbClusterIdentifier = "some example string",
        SnapshotIdentifier = "some example string",
        Engine = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreDbClusterFromSnapshotRequest](src/AmazonDocumentdb/Requests/DbClusterApi/RestoreDbClusterFromSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RestoreDbClusterFromSnapshotError](src/AmazonDocumentdb/Errors/RestoreDbClusterFromSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RestoreDbClusterFromSnapshotError&gt;&gt; RestoreDbClusterFromSnapshotAsResult(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreDbClusterToPointInTime(RestoreDbClusterToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores a cluster to an arbitrary point in time. Users can restore to any point in time before LatestRestorableTime for up to BackupRetentionPeriod days. The target cluster is created from the source cluster with the same configuration as the original cluster, except that the new cluster is created with the default security group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.RestoreDbClusterToPointInTime(new RestoreDbClusterToPointInTimeRequest
    {
        Body = new ActionRestoreDbClusterToPointInTimeRequest
        {
            DbClusterIdentifier = "some example string",
            SourceDbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<RestoreDbClusterToPointInTimeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.RestoreDbClusterToPointInTimeAsResult(new RestoreDbClusterToPointInTimeRequest
{
    Body = new ActionRestoreDbClusterToPointInTimeRequest
    {
        DbClusterIdentifier = "some example string",
        SourceDbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreDbClusterToPointInTimeRequest](src/AmazonDocumentdb/Requests/DbClusterApi/RestoreDbClusterToPointInTimeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RestoreDbClusterToPointInTimeError](src/AmazonDocumentdb/Errors/RestoreDbClusterToPointInTimeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RestoreDbClusterToPointInTimeError&gt;&gt; RestoreDbClusterToPointInTimeAsResult(RestoreDbClusterToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartDbCluster(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restarts the stopped cluster that is specified by DBClusterIdentifier. For more information, see Stopping and Starting an Amazon DocumentDB Cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.StartDbCluster(new StartDbClusterRequest
    {
        Body = new ActionStartDbClusterRequest { DbClusterIdentifier = "some example string" },
    });
}
catch (ApiException<StartDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.StartDbClusterAsResult(new StartDbClusterRequest
{
    Body = new ActionStartDbClusterRequest { DbClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDbClusterRequest](src/AmazonDocumentdb/Requests/DbClusterApi/StartDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[StartDbClusterError](src/AmazonDocumentdb/Errors/StartDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartDbClusterError&gt;&gt; StartDbClusterAsResult(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopDbCluster(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the running cluster that is specified by DBClusterIdentifier. The cluster must be in the available state. For more information, see Stopping and Starting an Amazon DocumentDB Cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterApi.StopDbCluster(new StopDbClusterRequest
    {
        Body = new ActionStopDbClusterRequest { DbClusterIdentifier = "some example string" },
    });
}
catch (ApiException<StopDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterApi.StopDbClusterAsResult(new StopDbClusterRequest
{
    Body = new ActionStopDbClusterRequest { DbClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDbClusterRequest](src/AmazonDocumentdb/Requests/DbClusterApi/StopDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[StopDbClusterError](src/AmazonDocumentdb/Errors/StopDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopDbClusterError&gt;&gt; StopDbClusterAsResult(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterParameterGroupApi

> Source: [DbClusterParameterGroupApi](src/AmazonDocumentdb/Api/DbClusterParameterGroupApi.cs)

<details>
<summary><code>Task CreateDbClusterParameterGroup(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new cluster parameter group. Parameters in a cluster parameter group apply to all of the instances in a cluster. A cluster parameter group is initially created with the default parameters for the database engine used by instances in the cluster. In Amazon DocumentDB, you cannot make modifications directly to the default.docdb3.6 cluster parameter group. If your Amazon DocumentDB cluster is using the default cluster parameter group and you want to modify a value in it, you must first create a new parameter group or copy an existing parameter group, modify it, and then apply the modified parameter group to your cluster. For the new cluster parameter group and associated settings to take effect, you must then reboot the instances in the cluster without failover. For more information, see Modifying Amazon DocumentDB Cluster Parameter Groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.CreateDbClusterParameterGroup(new CreateDbClusterParameterGroupRequest
    {
        Body = new ActionCreateDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            DbParameterGroupFamily = "some example string",
            Description = "some example string",
        },
    });
}
catch (ApiException<CreateDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.CreateDbClusterParameterGroupAsResult(
    new CreateDbClusterParameterGroupRequest
    {
        Body = new ActionCreateDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            DbParameterGroupFamily = "some example string",
            Description = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterParameterGroupRequest](src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/CreateDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateDbClusterParameterGroupError](src/AmazonDocumentdb/Errors/CreateDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbClusterParameterGroupError&gt;&gt; CreateDbClusterParameterGroupAsResult(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbClusterParameterGroup(DeleteDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified cluster parameter group. The cluster parameter group to be deleted can't be associated with any clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.DeleteDbClusterParameterGroup(new DeleteDbClusterParameterGroupRequest
    {
        Body = new ActionDeleteDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
}
catch (ApiException<DeleteDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.DeleteDbClusterParameterGroupAsResult(
    new DeleteDbClusterParameterGroupRequest
    {
        Body = new ActionDeleteDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterParameterGroupRequest](src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/DeleteDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteDbClusterParameterGroupError](src/AmazonDocumentdb/Errors/DeleteDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbClusterParameterGroupError&gt;&gt; DeleteDbClusterParameterGroupAsResult(DeleteDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterParameterGroups(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DBClusterParameterGroup descriptions. If a DBClusterParameterGroupName parameter is specified, the list contains only the description of the specified cluster parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.DescribeDbClusterParameterGroups(new DescribeDbClusterParameterGroupsRequest
    {
        Body = new ActionDescribeDbClusterParameterGroupsRequest(),
    });
}
catch (ApiException<DescribeDbClusterParameterGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.DescribeDbClusterParameterGroupsAsResult(
    new DescribeDbClusterParameterGroupsRequest { Body = new ActionDescribeDbClusterParameterGroupsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterParameterGroupsRequest](src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/DescribeDbClusterParameterGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterParameterGroupsError](src/AmazonDocumentdb/Errors/DescribeDbClusterParameterGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterParameterGroupsError&gt;&gt; DescribeDbClusterParameterGroupsAsResult(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbClusterParameterGroup(ModifyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a cluster parameter group. To modify more than one parameter, submit a list of the following: ParameterName, ParameterValue, and ApplyMethod. A maximum of 20 parameters can be modified in a single request. Changes to dynamic parameters are applied immediately. Changes to static parameters require a reboot or maintenance window before the change can take effect. After you create a cluster parameter group, you should wait at least 5 minutes before creating your first cluster that uses that cluster parameter group as the default parameter group. This allows Amazon DocumentDB to fully complete the create action before the parameter group is used as the default for a new cluster. This step is especially important for parameters that are critical when creating the default database for a cluster, such as the character set for the default database defined by the character_set_database parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.ModifyDbClusterParameterGroup(new ModifyDbClusterParameterGroupRequest
    {
        Body = new ActionModifyDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            Parameters = [new Parameter()],
        },
    });
}
catch (ApiException<ModifyDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.ModifyDbClusterParameterGroupAsResult(
    new ModifyDbClusterParameterGroupRequest
    {
        Body = new ActionModifyDbClusterParameterGroupRequest
        {
            DbClusterParameterGroupName = "some example string",
            Parameters = [new Parameter()],
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterParameterGroupRequest](src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/ModifyDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyDbClusterParameterGroupError](src/AmazonDocumentdb/Errors/ModifyDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbClusterParameterGroupError&gt;&gt; ModifyDbClusterParameterGroupAsResult(ModifyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResetDbClusterParameterGroup(ResetDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a cluster parameter group to the default value. To reset specific parameters, submit a list of the following: ParameterName and ApplyMethod. To reset the entire cluster parameter group, specify the DBClusterParameterGroupName and ResetAllParameters parameters. When you reset the entire group, dynamic parameters are updated immediately and static parameters are set to pending-reboot to take effect on the next DB instance reboot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterParameterGroupApi.ResetDbClusterParameterGroup(new ResetDbClusterParameterGroupRequest
    {
        Body = new ActionResetDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
}
catch (ApiException<ResetDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterParameterGroupApi.ResetDbClusterParameterGroupAsResult(
    new ResetDbClusterParameterGroupRequest
    {
        Body = new ActionResetDbClusterParameterGroupRequest { DbClusterParameterGroupName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetDbClusterParameterGroupRequest](src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/ResetDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ResetDbClusterParameterGroupError](src/AmazonDocumentdb/Errors/ResetDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResetDbClusterParameterGroupError&gt;&gt; ResetDbClusterParameterGroupAsResult(ResetDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbClusterSnapshotApi

> Source: [DbClusterSnapshotApi](src/AmazonDocumentdb/Api/DbClusterSnapshotApi.cs)

<details>
<summary><code>Task CreateDbClusterSnapshot(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a snapshot of a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterSnapshotApi.CreateDbClusterSnapshot(new CreateDbClusterSnapshotRequest
    {
        Body = new ActionCreateDbClusterSnapshotRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
            DbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<CreateDbClusterSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterSnapshotApi.CreateDbClusterSnapshotAsResult(new CreateDbClusterSnapshotRequest
{
    Body = new ActionCreateDbClusterSnapshotRequest
    {
        DbClusterSnapshotIdentifier = "some example string",
        DbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbClusterSnapshotRequest](src/AmazonDocumentdb/Requests/DbClusterSnapshotApi/CreateDbClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateDbClusterSnapshotError](src/AmazonDocumentdb/Errors/CreateDbClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbClusterSnapshotError&gt;&gt; CreateDbClusterSnapshotAsResult(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbClusterSnapshot(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a cluster snapshot. If the snapshot is being copied, the copy operation is terminated. The cluster snapshot must be in the available state to be deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterSnapshotApi.DeleteDbClusterSnapshot(new DeleteDbClusterSnapshotRequest
    {
        Body = new ActionDeleteDbClusterSnapshotRequest { DbClusterSnapshotIdentifier = "some example string" },
    });
}
catch (ApiException<DeleteDbClusterSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterSnapshotApi.DeleteDbClusterSnapshotAsResult(new DeleteDbClusterSnapshotRequest
{
    Body = new ActionDeleteDbClusterSnapshotRequest { DbClusterSnapshotIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbClusterSnapshotRequest](src/AmazonDocumentdb/Requests/DbClusterSnapshotApi/DeleteDbClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteDbClusterSnapshotError](src/AmazonDocumentdb/Errors/DeleteDbClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbClusterSnapshotError&gt;&gt; DeleteDbClusterSnapshotAsResult(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterSnapshots(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about cluster snapshots. This API operation supports pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbClusterSnapshotApi.DescribeDbClusterSnapshots(new DescribeDbClusterSnapshotsRequest
    {
        Body = new ActionDescribeDbClusterSnapshotsRequest(),
    });
}
catch (ApiException<DescribeDbClusterSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbClusterSnapshotApi.DescribeDbClusterSnapshotsAsResult(new DescribeDbClusterSnapshotsRequest
{
    Body = new ActionDescribeDbClusterSnapshotsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterSnapshotsRequest](src/AmazonDocumentdb/Requests/DbClusterSnapshotApi/DescribeDbClusterSnapshotsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterSnapshotsError](src/AmazonDocumentdb/Errors/DescribeDbClusterSnapshotsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterSnapshotsError&gt;&gt; DescribeDbClusterSnapshotsAsResult(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DbSubnetGroupApi

> Source: [DbSubnetGroupApi](src/AmazonDocumentdb/Api/DbSubnetGroupApi.cs)

<details>
<summary><code>Task CreateDbSubnetGroup(CreateDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new subnet group. subnet groups must contain at least one subnet in at least two Availability Zones in the Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbSubnetGroupApi.CreateDbSubnetGroup(new CreateDbSubnetGroupRequest
    {
        Body = new ActionCreateDbSubnetGroupRequest
        {
            DbSubnetGroupName = "some example string",
            DbSubnetGroupDescription = "some example string",
            SubnetIds = ["some example string"],
        },
    });
}
catch (ApiException<CreateDbSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbSubnetGroupApi.CreateDbSubnetGroupAsResult(new CreateDbSubnetGroupRequest
{
    Body = new ActionCreateDbSubnetGroupRequest
    {
        DbSubnetGroupName = "some example string",
        DbSubnetGroupDescription = "some example string",
        SubnetIds = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDbSubnetGroupRequest](src/AmazonDocumentdb/Requests/DbSubnetGroupApi/CreateDbSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateDbSubnetGroupError](src/AmazonDocumentdb/Errors/CreateDbSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDbSubnetGroupError&gt;&gt; CreateDbSubnetGroupAsResult(CreateDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbSubnetGroup(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a subnet group. The specified database subnet group must not be associated with any DB instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbSubnetGroupApi.DeleteDbSubnetGroup(new DeleteDbSubnetGroupRequest
    {
        Body = new ActionDeleteDbSubnetGroupRequest { DbSubnetGroupName = "some example string" },
    });
}
catch (ApiException<DeleteDbSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbSubnetGroupApi.DeleteDbSubnetGroupAsResult(new DeleteDbSubnetGroupRequest
{
    Body = new ActionDeleteDbSubnetGroupRequest { DbSubnetGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbSubnetGroupRequest](src/AmazonDocumentdb/Requests/DbSubnetGroupApi/DeleteDbSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteDbSubnetGroupError](src/AmazonDocumentdb/Errors/DeleteDbSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbSubnetGroupError&gt;&gt; DeleteDbSubnetGroupAsResult(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbSubnetGroups(DescribeDbSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DBSubnetGroup descriptions. If a DBSubnetGroupName is specified, the list will contain only the descriptions of the specified DBSubnetGroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbSubnetGroupApi.DescribeDbSubnetGroups(new DescribeDbSubnetGroupsRequest
    {
        Body = new ActionDescribeDbSubnetGroupsRequest(),
    });
}
catch (ApiException<DescribeDbSubnetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbSubnetGroupApi.DescribeDbSubnetGroupsAsResult(new DescribeDbSubnetGroupsRequest
{
    Body = new ActionDescribeDbSubnetGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbSubnetGroupsRequest](src/AmazonDocumentdb/Requests/DbSubnetGroupApi/DescribeDbSubnetGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbSubnetGroupsError](src/AmazonDocumentdb/Errors/DescribeDbSubnetGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbSubnetGroupsError&gt;&gt; DescribeDbSubnetGroupsAsResult(DescribeDbSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbSubnetGroup(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing subnet group. subnet groups must contain at least one subnet in at least two Availability Zones in the Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DbSubnetGroupApi.ModifyDbSubnetGroup(new ModifyDbSubnetGroupRequest
    {
        Body = new ActionModifyDbSubnetGroupRequest
        {
            DbSubnetGroupName = "some example string",
            SubnetIds = ["some example string"],
        },
    });
}
catch (ApiException<ModifyDbSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DbSubnetGroupApi.ModifyDbSubnetGroupAsResult(new ModifyDbSubnetGroupRequest
{
    Body = new ActionModifyDbSubnetGroupRequest
    {
        DbSubnetGroupName = "some example string",
        SubnetIds = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbSubnetGroupRequest](src/AmazonDocumentdb/Requests/DbSubnetGroupApi/ModifyDbSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyDbSubnetGroupError](src/AmazonDocumentdb/Errors/ModifyDbSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbSubnetGroupError&gt;&gt; ModifyDbSubnetGroupAsResult(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventSubscriptionApi

> Source: [EventSubscriptionApi](src/AmazonDocumentdb/Api/EventSubscriptionApi.cs)

<details>
<summary><code>Task CreateEventSubscription(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DocumentDB event notification subscription. This action requires a topic Amazon Resource Name (ARN) created by using the Amazon DocumentDB console, the Amazon SNS console, or the Amazon SNS API. To obtain an ARN with Amazon SNS, you must create a topic in Amazon SNS and subscribe to the topic. The ARN is displayed in the Amazon SNS console. You can specify the type of source (SourceType) that you want to be notified of. You can also provide a list of Amazon DocumentDB sources (SourceIds) that trigger the events, and you can provide a list of event categories (EventCategories) for events that you want to be notified of. For example, you can specify SourceType = db-instance, SourceIds = mydbinstance1, mydbinstance2 and EventCategories = Availability, Backup. If you specify both the SourceType and SourceIds (such as SourceType = db-instance and SourceIdentifier = myDBInstance1), you are notified of all the db-instance events for the specified source. If you specify a SourceType but do not specify a SourceIdentifier, you receive notice of the events for that source type for all your Amazon DocumentDB sources. If you do not specify either the SourceType or the SourceId

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.CreateEventSubscription(new CreateEventSubscriptionRequest
    {
        Body = new ActionCreateEventSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SnsTopicArn = "some example string",
        },
    });
}
catch (ApiException<CreateEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.CreateEventSubscriptionAsResult(new CreateEventSubscriptionRequest
{
    Body = new ActionCreateEventSubscriptionRequest
    {
        SubscriptionName = "some example string",
        SnsTopicArn = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventSubscriptionRequest](src/AmazonDocumentdb/Requests/EventSubscriptionApi/CreateEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateEventSubscriptionError](src/AmazonDocumentdb/Errors/CreateEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateEventSubscriptionError&gt;&gt; CreateEventSubscriptionAsResult(CreateEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventSubscription(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon DocumentDB event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.DeleteEventSubscription(new DeleteEventSubscriptionRequest
    {
        Body = new ActionDeleteEventSubscriptionRequest { SubscriptionName = "some example string" },
    });
}
catch (ApiException<DeleteEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.DeleteEventSubscriptionAsResult(new DeleteEventSubscriptionRequest
{
    Body = new ActionDeleteEventSubscriptionRequest { SubscriptionName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventSubscriptionRequest](src/AmazonDocumentdb/Requests/EventSubscriptionApi/DeleteEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteEventSubscriptionError](src/AmazonDocumentdb/Errors/DeleteEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteEventSubscriptionError&gt;&gt; DeleteEventSubscriptionAsResult(DeleteEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventSubscriptions(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the subscription descriptions for a customer account. The description for a subscription includes SubscriptionName, SNSTopicARN, CustomerID, SourceType, SourceID, CreationTime, and Status. If you specify a SubscriptionName, lists the description for that subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.DescribeEventSubscriptions(new DescribeEventSubscriptionsRequest
    {
        Body = new ActionDescribeEventSubscriptionsRequest(),
    });
}
catch (ApiException<DescribeEventSubscriptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.DescribeEventSubscriptionsAsResult(new DescribeEventSubscriptionsRequest
{
    Body = new ActionDescribeEventSubscriptionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventSubscriptionsRequest](src/AmazonDocumentdb/Requests/EventSubscriptionApi/DescribeEventSubscriptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeEventSubscriptionsError](src/AmazonDocumentdb/Errors/DescribeEventSubscriptionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventSubscriptionsError&gt;&gt; DescribeEventSubscriptionsAsResult(DescribeEventSubscriptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyEventSubscription(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing Amazon DocumentDB event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventSubscriptionApi.ModifyEventSubscription(new ModifyEventSubscriptionRequest
    {
        Body = new ActionModifyEventSubscriptionRequest { SubscriptionName = "some example string" },
    });
}
catch (ApiException<ModifyEventSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventSubscriptionApi.ModifyEventSubscriptionAsResult(new ModifyEventSubscriptionRequest
{
    Body = new ActionModifyEventSubscriptionRequest { SubscriptionName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyEventSubscriptionRequest](src/AmazonDocumentdb/Requests/EventSubscriptionApi/ModifyEventSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyEventSubscriptionError](src/AmazonDocumentdb/Errors/ModifyEventSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyEventSubscriptionError&gt;&gt; ModifyEventSubscriptionAsResult(ModifyEventSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlobalClusterApi

> Source: [GlobalClusterApi](src/AmazonDocumentdb/Api/GlobalClusterApi.cs)

<details>
<summary><code>Task CreateGlobalCluster(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon DocumentDB global cluster that can span multiple multiple Amazon Web Services Regions. The global cluster contains one primary cluster with read-write capability, and up-to 10 read-only secondary clusters. Global clusters uses storage-based fast replication across regions with latencies less than one second, using dedicated infrastructure with no impact to your workload’s performance. You can create a global cluster that is initially empty, and then add a primary and a secondary to it. Or you can specify an existing cluster during the create operation, and this cluster becomes the primary of the global cluster. This action only applies to Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalClusterApi.CreateGlobalCluster(new CreateGlobalClusterRequest
    {
        Body = new ActionCreateGlobalClusterRequest { GlobalClusterIdentifier = "some example string" },
    });
}
catch (ApiException<CreateGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusterApi.CreateGlobalClusterAsResult(new CreateGlobalClusterRequest
{
    Body = new ActionCreateGlobalClusterRequest { GlobalClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlobalClusterRequest](src/AmazonDocumentdb/Requests/GlobalClusterApi/CreateGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CreateGlobalClusterError](src/AmazonDocumentdb/Errors/CreateGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateGlobalClusterError&gt;&gt; CreateGlobalClusterAsResult(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGlobalCluster(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a global cluster. The primary and secondary clusters must already be detached or deleted before attempting to delete a global cluster. This action only applies to Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalClusterApi.DeleteGlobalCluster(new DeleteGlobalClusterRequest
    {
        Body = new ActionDeleteGlobalClusterRequest { GlobalClusterIdentifier = "some example string" },
    });
}
catch (ApiException<DeleteGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusterApi.DeleteGlobalClusterAsResult(new DeleteGlobalClusterRequest
{
    Body = new ActionDeleteGlobalClusterRequest { GlobalClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGlobalClusterRequest](src/AmazonDocumentdb/Requests/GlobalClusterApi/DeleteGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteGlobalClusterError](src/AmazonDocumentdb/Errors/DeleteGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteGlobalClusterError&gt;&gt; DeleteGlobalClusterAsResult(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGlobalClusters(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about Amazon DocumentDB global clusters. This API supports pagination. This action only applies to Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalClusterApi.DescribeGlobalClusters(new DescribeGlobalClustersRequest
    {
        Body = new ActionDescribeGlobalClustersRequest(),
    });
}
catch (ApiException<DescribeGlobalClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusterApi.DescribeGlobalClustersAsResult(new DescribeGlobalClustersRequest
{
    Body = new ActionDescribeGlobalClustersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGlobalClustersRequest](src/AmazonDocumentdb/Requests/GlobalClusterApi/DescribeGlobalClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeGlobalClustersError](src/AmazonDocumentdb/Errors/DescribeGlobalClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeGlobalClustersError&gt;&gt; DescribeGlobalClustersAsResult(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyGlobalCluster(ModifyGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modify a setting for an Amazon DocumentDB global cluster. You can change one or more configuration parameters (for example: deletion protection), or the global cluster identifier by specifying these parameters and the new values in the request. This action only applies to Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalClusterApi.ModifyGlobalCluster(new ModifyGlobalClusterRequest
    {
        Body = new ActionModifyGlobalClusterRequest { GlobalClusterIdentifier = "some example string" },
    });
}
catch (ApiException<ModifyGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalClusterApi.ModifyGlobalClusterAsResult(new ModifyGlobalClusterRequest
{
    Body = new ActionModifyGlobalClusterRequest { GlobalClusterIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyGlobalClusterRequest](src/AmazonDocumentdb/Requests/GlobalClusterApi/ModifyGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyGlobalClusterError](src/AmazonDocumentdb/Errors/ModifyGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyGlobalClusterError&gt;&gt; ModifyGlobalClusterAsResult(ModifyGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDocumentdb/Api/Operations.cs)

<details>
<summary><code>Task AddSourceIdentifierToSubscription(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a source identifier to an existing event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AddSourceIdentifierToSubscription(new AddSourceIdentifierToSubscriptionRequest
    {
        Body = new ActionAddSourceIdentifierToSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
}
catch (ApiException<AddSourceIdentifierToSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AddSourceIdentifierToSubscriptionAsResult(
    new AddSourceIdentifierToSubscriptionRequest
    {
        Body = new ActionAddSourceIdentifierToSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddSourceIdentifierToSubscriptionRequest](src/AmazonDocumentdb/Requests/Operations/AddSourceIdentifierToSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[AddSourceIdentifierToSubscriptionError](src/AmazonDocumentdb/Errors/AddSourceIdentifierToSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddSourceIdentifierToSubscriptionError&gt;&gt; AddSourceIdentifierToSubscriptionAsResult(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ApplyPendingMaintenanceAction(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a pending maintenance action to a resource (for example, to an Amazon DocumentDB instance).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ApplyPendingMaintenanceAction(new ApplyPendingMaintenanceActionRequest
    {
        Body = new ActionApplyPendingMaintenanceActionRequest
        {
            ResourceIdentifier = "some example string",
            ApplyAction = "some example string",
            OptInType = "some example string",
        },
    });
}
catch (ApiException<ApplyPendingMaintenanceActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ApplyPendingMaintenanceActionAsResult(new ApplyPendingMaintenanceActionRequest
{
    Body = new ActionApplyPendingMaintenanceActionRequest
    {
        ResourceIdentifier = "some example string",
        ApplyAction = "some example string",
        OptInType = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApplyPendingMaintenanceActionRequest](src/AmazonDocumentdb/Requests/Operations/ApplyPendingMaintenanceActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ApplyPendingMaintenanceActionError](src/AmazonDocumentdb/Errors/ApplyPendingMaintenanceActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ApplyPendingMaintenanceActionError&gt;&gt; ApplyPendingMaintenanceActionAsResult(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApplyPendingMaintenanceActionOutput&gt; ApplyPendingMaintenanceAction1(ApplyPendingMaintenanceAction1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The type of pending maintenance action to be applied to the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ApplyPendingMaintenanceAction1(new ApplyPendingMaintenanceAction1Request());
    // TODO: Handle 'response' of type ApplyPendingMaintenanceActionOutput
}
catch (ApiException<ApplyPendingMaintenanceAction1Error> ex)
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
var result = await client.Operations.ApplyPendingMaintenanceAction1AsResult(
    new ApplyPendingMaintenanceAction1Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApplyPendingMaintenanceActionOutput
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

<code>[ApplyPendingMaintenanceAction1Request](src/AmazonDocumentdb/Requests/Operations/ApplyPendingMaintenanceAction1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApplyPendingMaintenanceActionOutput](src/AmazonDocumentdb/Models/ApplyPendingMaintenanceActionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ApplyPendingMaintenanceAction1Error](src/AmazonDocumentdb/Errors/ApplyPendingMaintenanceAction1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApplyPendingMaintenanceActionOutput, ApplyPendingMaintenanceAction1Error&gt;&gt; ApplyPendingMaintenanceAction1AsResult(ApplyPendingMaintenanceAction1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CopyClusterSnapshotOutput&gt; CopyClusterSnapshot(CopyClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies a snapshot of an elastic cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CopyClusterSnapshot(new CopyClusterSnapshotRequest
    {
        SnapshotArn = "some example string",
        Body = new ClusterSnapshotCopyRequest { TargetSnapshotName = "sampleSnapshotName" },
    });
    // TODO: Handle 'response' of type CopyClusterSnapshotOutput
}
catch (ApiException<CopyClusterSnapshotError> ex)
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
var result = await client.Operations.CopyClusterSnapshotAsResult(new CopyClusterSnapshotRequest
{
    SnapshotArn = "some example string",
    Body = new ClusterSnapshotCopyRequest { TargetSnapshotName = "sampleSnapshotName" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CopyClusterSnapshotOutput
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

<code>[CopyClusterSnapshotRequest](src/AmazonDocumentdb/Requests/Operations/CopyClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CopyClusterSnapshotOutput](src/AmazonDocumentdb/Models/CopyClusterSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CopyClusterSnapshotError](src/AmazonDocumentdb/Errors/CopyClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CopyClusterSnapshotOutput, CopyClusterSnapshotError&gt;&gt; CopyClusterSnapshotAsResult(CopyClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopyDbClusterParameterGroup(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies the specified cluster parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyDbClusterParameterGroup(new CopyDbClusterParameterGroupRequest
    {
        Body = new ActionCopyDbClusterParameterGroupRequest
        {
            SourceDbClusterParameterGroupIdentifier = "some example string",
            TargetDbClusterParameterGroupIdentifier = "some example string",
            TargetDbClusterParameterGroupDescription = "some example string",
        },
    });
}
catch (ApiException<CopyDbClusterParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyDbClusterParameterGroupAsResult(new CopyDbClusterParameterGroupRequest
{
    Body = new ActionCopyDbClusterParameterGroupRequest
    {
        SourceDbClusterParameterGroupIdentifier = "some example string",
        TargetDbClusterParameterGroupIdentifier = "some example string",
        TargetDbClusterParameterGroupDescription = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyDbClusterParameterGroupRequest](src/AmazonDocumentdb/Requests/Operations/CopyDbClusterParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CopyDbClusterParameterGroupError](src/AmazonDocumentdb/Errors/CopyDbClusterParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyDbClusterParameterGroupError&gt;&gt; CopyDbClusterParameterGroupAsResult(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopyDbClusterSnapshot(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies a snapshot of a cluster. To copy a cluster snapshot from a shared manual cluster snapshot, SourceDBClusterSnapshotIdentifier must be the Amazon Resource Name (ARN) of the shared cluster snapshot. You can only copy a shared DB cluster snapshot, whether encrypted or not, in the same Amazon Web Services Region. To cancel the copy operation after it is in progress, delete the target cluster snapshot identified by TargetDBClusterSnapshotIdentifier while that cluster snapshot is in the copying status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyDbClusterSnapshot(new CopyDbClusterSnapshotRequest
    {
        Body = new ActionCopyDbClusterSnapshotRequest
        {
            SourceDbClusterSnapshotIdentifier = "some example string",
            TargetDbClusterSnapshotIdentifier = "some example string",
        },
    });
}
catch (ApiException<CopyDbClusterSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyDbClusterSnapshotAsResult(new CopyDbClusterSnapshotRequest
{
    Body = new ActionCopyDbClusterSnapshotRequest
    {
        SourceDbClusterSnapshotIdentifier = "some example string",
        TargetDbClusterSnapshotIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyDbClusterSnapshotRequest](src/AmazonDocumentdb/Requests/Operations/CopyDbClusterSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[CopyDbClusterSnapshotError](src/AmazonDocumentdb/Errors/CopyDbClusterSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyDbClusterSnapshotError&gt;&gt; CopyDbClusterSnapshotAsResult(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDbInstance(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteDbInstance(new DeleteDbInstanceRequest
    {
        Body = new ActionDeleteDbInstanceRequest { DbInstanceIdentifier = "some example string" },
    });
}
catch (ApiException<DeleteDbInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteDbInstanceAsResult(new DeleteDbInstanceRequest
{
    Body = new ActionDeleteDbInstanceRequest { DbInstanceIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDbInstanceRequest](src/AmazonDocumentdb/Requests/Operations/DeleteDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DeleteDbInstanceError](src/AmazonDocumentdb/Errors/DeleteDbInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDbInstanceError&gt;&gt; DeleteDbInstanceAsResult(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCertificates(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of certificate authority (CA) certificates provided by Amazon DocumentDB for this Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeCertificates(new DescribeCertificatesRequest
    {
        Body = new ActionDescribeCertificatesRequest(),
    });
}
catch (ApiException<DescribeCertificatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeCertificatesAsResult(new DescribeCertificatesRequest
{
    Body = new ActionDescribeCertificatesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCertificatesRequest](src/AmazonDocumentdb/Requests/Operations/DescribeCertificatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeCertificatesError](src/AmazonDocumentdb/Errors/DescribeCertificatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCertificatesError&gt;&gt; DescribeCertificatesAsResult(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterParameters(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the detailed parameter list for a particular cluster parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDbClusterParameters(new DescribeDbClusterParametersRequest
    {
        Body = new ActionDescribeDbClusterParametersRequest { DbClusterParameterGroupName = "some example string" },
    });
}
catch (ApiException<DescribeDbClusterParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDbClusterParametersAsResult(new DescribeDbClusterParametersRequest
{
    Body = new ActionDescribeDbClusterParametersRequest { DbClusterParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterParametersRequest](src/AmazonDocumentdb/Requests/Operations/DescribeDbClusterParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterParametersError](src/AmazonDocumentdb/Errors/DescribeDbClusterParametersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterParametersError&gt;&gt; DescribeDbClusterParametersAsResult(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbClusterSnapshotAttributes(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of cluster snapshot attribute names and values for a manual DB cluster snapshot. When you share snapshots with other Amazon Web Services accounts, DescribeDBClusterSnapshotAttributes returns the restore attribute and a list of IDs for the Amazon Web Services accounts that are authorized to copy or restore the manual cluster snapshot. If all is included in the list of values for the restore attribute, then the manual cluster snapshot is public and can be copied or restored by all Amazon Web Services accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDbClusterSnapshotAttributes(new DescribeDbClusterSnapshotAttributesRequest
    {
        Body = new ActionDescribeDbClusterSnapshotAttributesRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
        },
    });
}
catch (ApiException<DescribeDbClusterSnapshotAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDbClusterSnapshotAttributesAsResult(
    new DescribeDbClusterSnapshotAttributesRequest
    {
        Body = new ActionDescribeDbClusterSnapshotAttributesRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbClusterSnapshotAttributesRequest](src/AmazonDocumentdb/Requests/Operations/DescribeDbClusterSnapshotAttributesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribeDbClusterSnapshotAttributesError](src/AmazonDocumentdb/Errors/DescribeDbClusterSnapshotAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDbClusterSnapshotAttributesError&gt;&gt; DescribeDbClusterSnapshotAttributesAsResult(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDbEngineVersions(DescribeDbEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the available engines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDbEngineVersions(new DescribeDbEngineVersionsRequest
    {
        Body = new ActionDescribeDbEngineVersionsRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDbEngineVersionsAsResult(new DescribeDbEngineVersionsRequest
{
    Body = new ActionDescribeDbEngineVersionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDbEngineVersionsRequest](src/AmazonDocumentdb/Requests/Operations/DescribeDbEngineVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDocumentdb/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeDbEngineVersionsAsResult(DescribeDbEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEngineDefaultClusterParameters(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the default engine and system parameter information for the cluster database engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEngineDefaultClusterParameters(new DescribeEngineDefaultClusterParametersRequest
    {
        Body = new ActionDescribeEngineDefaultClusterParametersRequest
        {
            DbParameterGroupFamily = "some example string",
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEngineDefaultClusterParametersAsResult(
    new DescribeEngineDefaultClusterParametersRequest
    {
        Body = new ActionDescribeEngineDefaultClusterParametersRequest
        {
            DbParameterGroupFamily = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEngineDefaultClusterParametersRequest](src/AmazonDocumentdb/Requests/Operations/DescribeEngineDefaultClusterParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDocumentdb/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEngineDefaultClusterParametersAsResult(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventCategories(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays a list of categories for all event source types, or, if specified, for a specified source type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEventCategories(new DescribeEventCategoriesRequest
    {
        Body = new ActionDescribeEventCategoriesRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEventCategoriesAsResult(new DescribeEventCategoriesRequest
{
    Body = new ActionDescribeEventCategoriesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventCategoriesRequest](src/AmazonDocumentdb/Requests/Operations/DescribeEventCategoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDocumentdb/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEventCategoriesAsResult(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns events related to instances, security groups, snapshots, and DB parameter groups for the past 14 days. You can obtain events specific to a particular DB instance, security group, snapshot, or parameter group by providing the name as a parameter. By default, the events of the past hour are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEvents(new DescribeEventsRequest { Body = new ActionDescribeEventsRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEventsAsResult(new DescribeEventsRequest
{
    Body = new ActionDescribeEventsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsRequest](src/AmazonDocumentdb/Requests/Operations/DescribeEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDocumentdb/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEventsAsResult(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeOrderableDbInstanceOptions(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of orderable instance options for the specified engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeOrderableDbInstanceOptions(new DescribeOrderableDbInstanceOptionsRequest
    {
        Body = new ActionDescribeOrderableDbInstanceOptionsRequest { Engine = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeOrderableDbInstanceOptionsAsResult(
    new DescribeOrderableDbInstanceOptionsRequest
    {
        Body = new ActionDescribeOrderableDbInstanceOptionsRequest { Engine = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrderableDbInstanceOptionsRequest](src/AmazonDocumentdb/Requests/Operations/DescribeOrderableDbInstanceOptionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDocumentdb/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeOrderableDbInstanceOptionsAsResult(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePendingMaintenanceActions(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of resources (for example, instances) that have at least one pending maintenance action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribePendingMaintenanceActions(new DescribePendingMaintenanceActionsRequest
    {
        Body = new ActionDescribePendingMaintenanceActionsRequest(),
    });
}
catch (ApiException<DescribePendingMaintenanceActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribePendingMaintenanceActionsAsResult(
    new DescribePendingMaintenanceActionsRequest { Body = new ActionDescribePendingMaintenanceActionsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePendingMaintenanceActionsRequest](src/AmazonDocumentdb/Requests/Operations/DescribePendingMaintenanceActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[DescribePendingMaintenanceActionsError](src/AmazonDocumentdb/Errors/DescribePendingMaintenanceActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribePendingMaintenanceActionsError&gt;&gt; DescribePendingMaintenanceActionsAsResult(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServerlessV2PlatformVersions(DescribeServerlessV2PlatformVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the properties of specific platform versions for Amazon DocumentDB Serverless v2.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeServerlessV2PlatformVersions(new DescribeServerlessV2PlatformVersionsRequest
    {
        Body = new ActionDescribeServerlessV2PlatformVersionsRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeServerlessV2PlatformVersionsAsResult(
    new DescribeServerlessV2PlatformVersionsRequest { Body = new ActionDescribeServerlessV2PlatformVersionsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServerlessV2PlatformVersionsRequest](src/AmazonDocumentdb/Requests/Operations/DescribeServerlessV2PlatformVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDocumentdb/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeServerlessV2PlatformVersionsAsResult(DescribeServerlessV2PlatformVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FailoverDbCluster(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Forces a failover for a cluster. A failover for a cluster promotes one of the Amazon DocumentDB replicas (read-only instances) in the cluster to be the primary instance (the cluster writer). If the primary instance fails, Amazon DocumentDB automatically fails over to an Amazon DocumentDB replica, if one exists. You can force a failover when you want to simulate a failure of a primary instance for testing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.FailoverDbCluster(new FailoverDbClusterRequest
    {
        Body = new ActionFailoverDbClusterRequest(),
    });
}
catch (ApiException<FailoverDbClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.FailoverDbClusterAsResult(new FailoverDbClusterRequest
{
    Body = new ActionFailoverDbClusterRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FailoverDbClusterRequest](src/AmazonDocumentdb/Requests/Operations/FailoverDbClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[FailoverDbClusterError](src/AmazonDocumentdb/Errors/FailoverDbClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, FailoverDbClusterError&gt;&gt; FailoverDbClusterAsResult(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FailoverGlobalCluster(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Promotes the specified secondary DB cluster to be the primary DB cluster in the global cluster when failing over a global cluster occurs. Use this operation to respond to an unplanned event, such as a regional disaster in the primary region. Failing over can result in a loss of write transaction data that wasn't replicated to the chosen secondary before the failover event occurred. However, the recovery process that promotes a DB instance on the chosen seconday DB cluster to be the primary writer DB instance guarantees that the data is in a transactionally consistent state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.FailoverGlobalCluster(new FailoverGlobalClusterRequest
    {
        Body = new ActionFailoverGlobalClusterRequest
        {
            GlobalClusterIdentifier = "some example string",
            TargetDbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<FailoverGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.FailoverGlobalClusterAsResult(new FailoverGlobalClusterRequest
{
    Body = new ActionFailoverGlobalClusterRequest
    {
        GlobalClusterIdentifier = "some example string",
        TargetDbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FailoverGlobalClusterRequest](src/AmazonDocumentdb/Requests/Operations/FailoverGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[FailoverGlobalClusterError](src/AmazonDocumentdb/Errors/FailoverGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, FailoverGlobalClusterError&gt;&gt; FailoverGlobalClusterAsResult(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPendingMaintenanceActionOutput&gt; GetPendingMaintenanceAction(GetPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all maintenance actions that are pending.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPendingMaintenanceAction(new GetPendingMaintenanceActionRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GetPendingMaintenanceActionOutput
}
catch (ApiException<GetPendingMaintenanceActionError> ex)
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
var result = await client.Operations.GetPendingMaintenanceActionAsResult(new GetPendingMaintenanceActionRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetPendingMaintenanceActionOutput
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

<code>[GetPendingMaintenanceActionRequest](src/AmazonDocumentdb/Requests/Operations/GetPendingMaintenanceActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPendingMaintenanceActionOutput](src/AmazonDocumentdb/Models/GetPendingMaintenanceActionOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[GetPendingMaintenanceActionError](src/AmazonDocumentdb/Errors/GetPendingMaintenanceActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetPendingMaintenanceActionOutput, GetPendingMaintenanceActionError&gt;&gt; GetPendingMaintenanceActionAsResult(GetPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClusterSnapshotsOutput&gt; ListClusterSnapshots2(ListClusterSnapshots2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about snapshots for a specified elastic cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListClusterSnapshots2(new ListClusterSnapshots2Request());
    // TODO: Handle 'response' of type ListClusterSnapshotsOutput
}
catch (ApiException<ListClusterSnapshots2Error> ex)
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
var result = await client.Operations.ListClusterSnapshots2AsResult(new ListClusterSnapshots2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClusterSnapshotsOutput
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

<code>[ListClusterSnapshots2Request](src/AmazonDocumentdb/Requests/Operations/ListClusterSnapshots2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClusterSnapshotsOutput](src/AmazonDocumentdb/Models/ListClusterSnapshotsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListClusterSnapshots2Error](src/AmazonDocumentdb/Errors/ListClusterSnapshots2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClusterSnapshotsOutput, ListClusterSnapshots2Error&gt;&gt; ListClusterSnapshots2AsResult(ListClusterSnapshots2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClustersOutput&gt; ListClusters2(ListClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about provisioned Amazon DocumentDB elastic clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListClusters2(new ListClusters2Request());
    // TODO: Handle 'response' of type ListClustersOutput
}
catch (ApiException<ListClusters2Error> ex)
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
var result = await client.Operations.ListClusters2AsResult(new ListClusters2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListClustersOutput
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

<code>[ListClusters2Request](src/AmazonDocumentdb/Requests/Operations/ListClusters2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClustersOutput](src/AmazonDocumentdb/Models/ListClustersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListClusters2Error](src/AmazonDocumentdb/Errors/ListClusters2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListClustersOutput, ListClusters2Error&gt;&gt; ListClusters2AsResult(ListClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPendingMaintenanceActionsOutput&gt; ListPendingMaintenanceActions(ListPendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all maintenance actions that are pending.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListPendingMaintenanceActions(new ListPendingMaintenanceActionsRequest());
    // TODO: Handle 'response' of type ListPendingMaintenanceActionsOutput
}
catch (ApiException<ListPendingMaintenanceActionsError> ex)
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
var result = await client.Operations.ListPendingMaintenanceActionsAsResult(new ListPendingMaintenanceActionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListPendingMaintenanceActionsOutput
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

<code>[ListPendingMaintenanceActionsRequest](src/AmazonDocumentdb/Requests/Operations/ListPendingMaintenanceActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPendingMaintenanceActionsOutput](src/AmazonDocumentdb/Models/ListPendingMaintenanceActionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListPendingMaintenanceActionsError](src/AmazonDocumentdb/Errors/ListPendingMaintenanceActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListPendingMaintenanceActionsOutput, ListPendingMaintenanceActionsError&gt;&gt; ListPendingMaintenanceActionsAsResult(ListPendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbClusterSnapshotAttribute(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an attribute and values to, or removes an attribute and values from, a manual cluster snapshot. To share a manual cluster snapshot with other Amazon Web Services accounts, specify restore as the AttributeName, and use the ValuesToAdd parameter to add a list of IDs of the Amazon Web Services accounts that are authorized to restore the manual cluster snapshot. Use the value all to make the manual cluster snapshot public, which means that it can be copied or restored by all Amazon Web Services accounts. Do not add the all value for any manual cluster snapshots that contain private information that you don't want available to all Amazon Web Services accounts. If a manual cluster snapshot is encrypted, it can be shared, but only by specifying a list of authorized Amazon Web Services account IDs for the ValuesToAdd parameter. You can't use all as a value for that parameter in this case.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyDbClusterSnapshotAttribute(new ModifyDbClusterSnapshotAttributeRequest
    {
        Body = new ActionModifyDbClusterSnapshotAttributeRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
            AttributeName = "some example string",
        },
    });
}
catch (ApiException<ModifyDbClusterSnapshotAttributeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyDbClusterSnapshotAttributeAsResult(
    new ModifyDbClusterSnapshotAttributeRequest
    {
        Body = new ActionModifyDbClusterSnapshotAttributeRequest
        {
            DbClusterSnapshotIdentifier = "some example string",
            AttributeName = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbClusterSnapshotAttributeRequest](src/AmazonDocumentdb/Requests/Operations/ModifyDbClusterSnapshotAttributeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyDbClusterSnapshotAttributeError](src/AmazonDocumentdb/Errors/ModifyDbClusterSnapshotAttributeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbClusterSnapshotAttributeError&gt;&gt; ModifyDbClusterSnapshotAttributeAsResult(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyDbInstance(ModifyDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies settings for an instance. You can change one or more database configuration parameters by specifying these parameters and the new values in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyDbInstance(new ModifyDbInstanceRequest
    {
        Body = new ActionModifyDbInstanceRequest { DbInstanceIdentifier = "some example string" },
    });
}
catch (ApiException<ModifyDbInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyDbInstanceAsResult(new ModifyDbInstanceRequest
{
    Body = new ActionModifyDbInstanceRequest { DbInstanceIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyDbInstanceRequest](src/AmazonDocumentdb/Requests/Operations/ModifyDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ModifyDbInstanceError](src/AmazonDocumentdb/Errors/ModifyDbInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyDbInstanceError&gt;&gt; ModifyDbInstanceAsResult(ModifyDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootDbInstance(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You might need to reboot your instance, usually for maintenance reasons. For example, if you make certain changes, or if you change the cluster parameter group that is associated with the instance, you must reboot the instance for the changes to take effect. Rebooting an instance restarts the database engine service. Rebooting an instance results in a momentary outage, during which the instance status is set to rebooting.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RebootDbInstance(new RebootDbInstanceRequest
    {
        Body = new ActionRebootDbInstanceRequest { DbInstanceIdentifier = "some example string" },
    });
}
catch (ApiException<RebootDbInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RebootDbInstanceAsResult(new RebootDbInstanceRequest
{
    Body = new ActionRebootDbInstanceRequest { DbInstanceIdentifier = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootDbInstanceRequest](src/AmazonDocumentdb/Requests/Operations/RebootDbInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RebootDbInstanceError](src/AmazonDocumentdb/Errors/RebootDbInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RebootDbInstanceError&gt;&gt; RebootDbInstanceAsResult(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveFromGlobalCluster(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detaches an Amazon DocumentDB secondary cluster from a global cluster. The cluster becomes a standalone cluster with read-write capability instead of being read-only and receiving data from a primary in a different region. This action only applies to Amazon DocumentDB clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveFromGlobalCluster(new RemoveFromGlobalClusterRequest
    {
        Body = new ActionRemoveFromGlobalClusterRequest
        {
            GlobalClusterIdentifier = "some example string",
            DbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<RemoveFromGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveFromGlobalClusterAsResult(new RemoveFromGlobalClusterRequest
{
    Body = new ActionRemoveFromGlobalClusterRequest
    {
        GlobalClusterIdentifier = "some example string",
        DbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveFromGlobalClusterRequest](src/AmazonDocumentdb/Requests/Operations/RemoveFromGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RemoveFromGlobalClusterError](src/AmazonDocumentdb/Errors/RemoveFromGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveFromGlobalClusterError&gt;&gt; RemoveFromGlobalClusterAsResult(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveSourceIdentifierFromSubscription(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a source identifier from an existing Amazon DocumentDB event notification subscription.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemoveSourceIdentifierFromSubscription(new RemoveSourceIdentifierFromSubscriptionRequest
    {
        Body = new ActionRemoveSourceIdentifierFromSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
}
catch (ApiException<RemoveSourceIdentifierFromSubscriptionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RemoveSourceIdentifierFromSubscriptionAsResult(
    new RemoveSourceIdentifierFromSubscriptionRequest
    {
        Body = new ActionRemoveSourceIdentifierFromSubscriptionRequest
        {
            SubscriptionName = "some example string",
            SourceIdentifier = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveSourceIdentifierFromSubscriptionRequest](src/AmazonDocumentdb/Requests/Operations/RemoveSourceIdentifierFromSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RemoveSourceIdentifierFromSubscriptionError](src/AmazonDocumentdb/Errors/RemoveSourceIdentifierFromSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveSourceIdentifierFromSubscriptionError&gt;&gt; RemoveSourceIdentifierFromSubscriptionAsResult(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RestoreClusterFromSnapshotOutput&gt; RestoreClusterFromSnapshot(RestoreClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores an elastic cluster from a snapshot.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RestoreClusterFromSnapshot(new RestoreClusterFromSnapshotRequest
    {
        SnapshotArn = "some example string",
    });
    // TODO: Handle 'response' of type RestoreClusterFromSnapshotOutput
}
catch (ApiException<RestoreClusterFromSnapshotError> ex)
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
var result = await client.Operations.RestoreClusterFromSnapshotAsResult(new RestoreClusterFromSnapshotRequest
{
    SnapshotArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RestoreClusterFromSnapshotOutput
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

<code>[RestoreClusterFromSnapshotRequest](src/AmazonDocumentdb/Requests/Operations/RestoreClusterFromSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RestoreClusterFromSnapshotOutput](src/AmazonDocumentdb/Models/RestoreClusterFromSnapshotOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RestoreClusterFromSnapshotError](src/AmazonDocumentdb/Errors/RestoreClusterFromSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RestoreClusterFromSnapshotOutput, RestoreClusterFromSnapshotError&gt;&gt; RestoreClusterFromSnapshotAsResult(RestoreClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartClusterOutput&gt; StartCluster(StartClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restarts the stopped elastic cluster that is specified by clusterARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartCluster(new StartClusterRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type StartClusterOutput
}
catch (ApiException<StartClusterError> ex)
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
var result = await client.Operations.StartClusterAsResult(new StartClusterRequest
{
    ClusterArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartClusterOutput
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

<code>[StartClusterRequest](src/AmazonDocumentdb/Requests/Operations/StartClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartClusterOutput](src/AmazonDocumentdb/Models/StartClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[StartClusterError](src/AmazonDocumentdb/Errors/StartClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartClusterOutput, StartClusterError&gt;&gt; StartClusterAsResult(StartClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopClusterOutput&gt; StopCluster(StopClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the running elastic cluster that is specified by clusterArn. The elastic cluster must be in the available state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopCluster(new StopClusterRequest { ClusterArn = "some example string" });
    // TODO: Handle 'response' of type StopClusterOutput
}
catch (ApiException<StopClusterError> ex)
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
var result = await client.Operations.StopClusterAsResult(new StopClusterRequest { ClusterArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopClusterOutput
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

<code>[StopClusterRequest](src/AmazonDocumentdb/Requests/Operations/StopClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopClusterOutput](src/AmazonDocumentdb/Models/StopClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[StopClusterError](src/AmazonDocumentdb/Errors/StopClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopClusterOutput, StopClusterError&gt;&gt; StopClusterAsResult(StopClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SwitchoverGlobalCluster(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Switches over the specified secondary Amazon DocumentDB cluster to be the new primary Amazon DocumentDB cluster in the global database cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SwitchoverGlobalCluster(new SwitchoverGlobalClusterRequest
    {
        Body = new ActionSwitchoverGlobalClusterRequest
        {
            GlobalClusterIdentifier = "some example string",
            TargetDbClusterIdentifier = "some example string",
        },
    });
}
catch (ApiException<SwitchoverGlobalClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SwitchoverGlobalClusterAsResult(new SwitchoverGlobalClusterRequest
{
    Body = new ActionSwitchoverGlobalClusterRequest
    {
        GlobalClusterIdentifier = "some example string",
        TargetDbClusterIdentifier = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SwitchoverGlobalClusterRequest](src/AmazonDocumentdb/Requests/Operations/SwitchoverGlobalClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[SwitchoverGlobalClusterError](src/AmazonDocumentdb/Errors/SwitchoverGlobalClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SwitchoverGlobalClusterError&gt;&gt; SwitchoverGlobalClusterAsResult(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TagApi

> Source: [TagApi](src/AmazonDocumentdb/Api/TagApi.cs)

<details>
<summary><code>Task AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds metadata tags to an Amazon DocumentDB resource. You can use these tags with cost allocation reporting to track costs that are associated with Amazon DocumentDB resources or in a Condition statement in an Identity and Access Management (IAM) policy for Amazon DocumentDB.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.AddTagsToResource(new AddTagsToResourceRequest
    {
        Body = new ActionAddTagsToResourceRequest { ResourceName = "some example string", Tags = [new Tag()] },
    });
}
catch (ApiException<AddTagsToResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.AddTagsToResourceAsResult(new AddTagsToResourceRequest
{
    Body = new ActionAddTagsToResourceRequest { ResourceName = "some example string", Tags = [new Tag()] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToResourceRequest](src/AmazonDocumentdb/Requests/TagApi/AddTagsToResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[AddTagsToResourceError](src/AmazonDocumentdb/Errors/AddTagsToResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsToResourceError&gt;&gt; AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags on an Amazon DocumentDB resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.ListTagsForResource(new ListTagsForResourceRequest
    {
        Body = new ActionListTagsForResourceRequest { ResourceName = "some example string" },
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    Body = new ActionListTagsForResourceRequest { ResourceName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDocumentdb/Requests/TagApi/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDocumentdb/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApi(ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags on a elastic cluster resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TagApi.ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApi(
        new ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest
        {
            ResourceArn = "some example string",
        });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError> ex)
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
var result = await client.TagApi.ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiAsResult(
    new ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest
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

<code>[ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest](src/AmazonDocumentdb/Requests/TagApi/ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonDocumentdb/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError](src/AmazonDocumentdb/Errors/ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError&gt;&gt; ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiAsResult(ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes metadata tags from an Amazon DocumentDB resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.RemoveTagsFromResource(new RemoveTagsFromResourceRequest
    {
        Body = new ActionRemoveTagsFromResourceRequest
        {
            ResourceName = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<RemoveTagsFromResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.RemoveTagsFromResourceAsResult(new RemoveTagsFromResourceRequest
{
    Body = new ActionRemoveTagsFromResourceRequest
    {
        ResourceName = "some example string",
        TagKeys = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromResourceRequest](src/AmazonDocumentdb/Requests/TagApi/RemoveTagsFromResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromResourceError](src/AmazonDocumentdb/Errors/RemoveTagsFromResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsFromResourceError&gt;&gt; RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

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

Adds metadata tags to an elastic cluster resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TagApi.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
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
var result = await client.TagApi.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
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

<code>[TagResourceRequest](src/AmazonDocumentdb/Requests/TagApi/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDocumentdb/Errors/TagResourceError.cs)&gt;</code>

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

Removes metadata tags from an elastic cluster resource

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TagApi.UntagResource(new UntagResourceRequest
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
var result = await client.TagApi.UntagResourceAsResult(new UntagResourceRequest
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

<code>[UntagResourceRequest](src/AmazonDocumentdb/Requests/TagApi/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDocumentdb/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDocumentdb/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

