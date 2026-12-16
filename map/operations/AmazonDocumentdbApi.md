<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonDocumentdbApi — operations

Accessor: `client.AmazonDocumentdbApi` · Source: `src/AmazonDocumentdb/Api/AmazonDocumentdbApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbCluster(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbClusterError>> CreateDbClusterAsResult(CreateDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbClusterRequest` | `src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/CreateDbClusterRequest.cs` |
| `ActionCreateDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionCreateDbClusterRequest.cs` |
| `CreateDbClusterError` | `src/AmazonDocumentdb/Errors/CreateDbClusterError.cs` |

### CreateDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbInstance(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbInstanceError>> CreateDbInstanceAsResult(CreateDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbInstanceRequest` | `src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/CreateDbInstanceRequest.cs` |
| `ActionCreateDbInstanceRequest` | `src/AmazonDocumentdb/Models/ActionCreateDbInstanceRequest.cs` |
| `CreateDbInstanceError` | `src/AmazonDocumentdb/Errors/CreateDbInstanceError.cs` |

### DeleteDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbCluster(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbClusterError>> DeleteDbClusterAsResult(DeleteDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbClusterRequest` | `src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/DeleteDbClusterRequest.cs` |
| `ActionDeleteDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionDeleteDbClusterRequest.cs` |
| `DeleteDbClusterError` | `src/AmazonDocumentdb/Errors/DeleteDbClusterError.cs` |

### DescribeDbClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusters(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClustersError>> DescribeDbClustersAsResult(DescribeDbClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClustersRequest` | `src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/DescribeDbClustersRequest.cs` |
| `ActionDescribeDbClustersRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbClustersRequest.cs` |
| `DescribeDbClustersError` | `src/AmazonDocumentdb/Errors/DescribeDbClustersError.cs` |

### DescribeDbInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbInstances(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbInstancesError>> DescribeDbInstancesAsResult(DescribeDbInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbInstancesRequest` | `src/AmazonDocumentdb/Requests/AmazonDocumentdbApi/DescribeDbInstancesRequest.cs` |
| `ActionDescribeDbInstancesRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbInstancesRequest.cs` |
| `DescribeDbInstancesError` | `src/AmazonDocumentdb/Errors/DescribeDbInstancesError.cs` |

