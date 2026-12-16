<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterApi — operations

Accessor: `client.DbClusterApi` · Source: `src/AmazonDocumentdb/Api/DbClusterApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbCluster2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbCluster2(CreateDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbCluster2Error>> CreateDbCluster2AsResult(CreateDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbCluster2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbCluster2Request` | `src/AmazonDocumentdb/Requests/DbClusterApi/CreateDbCluster2Request.cs` |
| `ActionCreateDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionCreateDbClusterRequest.cs` |
| `CreateDbCluster2Error` | `src/AmazonDocumentdb/Errors/CreateDbCluster2Error.cs` |

### DeleteDbCluster2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbCluster2(DeleteDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbCluster2Error>> DeleteDbCluster2AsResult(DeleteDbCluster2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbCluster2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbCluster2Request` | `src/AmazonDocumentdb/Requests/DbClusterApi/DeleteDbCluster2Request.cs` |
| `ActionDeleteDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionDeleteDbClusterRequest.cs` |
| `DeleteDbCluster2Error` | `src/AmazonDocumentdb/Errors/DeleteDbCluster2Error.cs` |

### DescribeDbClusters2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusters2(DescribeDbClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusters2Error>> DescribeDbClusters2AsResult(DescribeDbClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusters2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusters2Request` | `src/AmazonDocumentdb/Requests/DbClusterApi/DescribeDbClusters2Request.cs` |
| `ActionDescribeDbClustersRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbClustersRequest.cs` |
| `DescribeDbClusters2Error` | `src/AmazonDocumentdb/Errors/DescribeDbClusters2Error.cs` |

### ModifyDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbCluster(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbClusterError>> ModifyDbClusterAsResult(ModifyDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbClusterRequest` | `src/AmazonDocumentdb/Requests/DbClusterApi/ModifyDbClusterRequest.cs` |
| `ActionModifyDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionModifyDbClusterRequest.cs` |
| `ModifyDbClusterError` | `src/AmazonDocumentdb/Errors/ModifyDbClusterError.cs` |

### RestoreDbClusterFromSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreDbClusterFromSnapshot(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RestoreDbClusterFromSnapshotError>> RestoreDbClusterFromSnapshotAsResult(RestoreDbClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreDbClusterFromSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreDbClusterFromSnapshotRequest` | `src/AmazonDocumentdb/Requests/DbClusterApi/RestoreDbClusterFromSnapshotRequest.cs` |
| `ActionRestoreDbClusterFromSnapshotRequest` | `src/AmazonDocumentdb/Models/ActionRestoreDbClusterFromSnapshotRequest.cs` |
| `RestoreDbClusterFromSnapshotError` | `src/AmazonDocumentdb/Errors/RestoreDbClusterFromSnapshotError.cs` |

### RestoreDbClusterToPointInTime

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreDbClusterToPointInTime(RestoreDbClusterToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RestoreDbClusterToPointInTimeError>> RestoreDbClusterToPointInTimeAsResult(RestoreDbClusterToPointInTimeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreDbClusterToPointInTimeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreDbClusterToPointInTimeRequest` | `src/AmazonDocumentdb/Requests/DbClusterApi/RestoreDbClusterToPointInTimeRequest.cs` |
| `ActionRestoreDbClusterToPointInTimeRequest` | `src/AmazonDocumentdb/Models/ActionRestoreDbClusterToPointInTimeRequest.cs` |
| `RestoreDbClusterToPointInTimeError` | `src/AmazonDocumentdb/Errors/RestoreDbClusterToPointInTimeError.cs` |

### StartDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `StartDbCluster(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartDbClusterError>> StartDbClusterAsResult(StartDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDbClusterRequest` | `src/AmazonDocumentdb/Requests/DbClusterApi/StartDbClusterRequest.cs` |
| `ActionStartDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionStartDbClusterRequest.cs` |
| `StartDbClusterError` | `src/AmazonDocumentdb/Errors/StartDbClusterError.cs` |

### StopDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `StopDbCluster(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopDbClusterError>> StopDbClusterAsResult(StopDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDbClusterRequest` | `src/AmazonDocumentdb/Requests/DbClusterApi/StopDbClusterRequest.cs` |
| `ActionStopDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionStopDbClusterRequest.cs` |
| `StopDbClusterError` | `src/AmazonDocumentdb/Errors/StopDbClusterError.cs` |

