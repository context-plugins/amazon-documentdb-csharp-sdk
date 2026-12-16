<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterSnapshotApi — operations

Accessor: `client.DbClusterSnapshotApi` · Source: `src/AmazonDocumentdb/Api/DbClusterSnapshotApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbClusterSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbClusterSnapshot(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbClusterSnapshotError>> CreateDbClusterSnapshotAsResult(CreateDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/DbClusterSnapshotApi/CreateDbClusterSnapshotRequest.cs` |
| `ActionCreateDbClusterSnapshotRequest` | `src/AmazonDocumentdb/Models/ActionCreateDbClusterSnapshotRequest.cs` |
| `CreateDbClusterSnapshotError` | `src/AmazonDocumentdb/Errors/CreateDbClusterSnapshotError.cs` |

### DeleteDbClusterSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbClusterSnapshot(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbClusterSnapshotError>> DeleteDbClusterSnapshotAsResult(DeleteDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/DbClusterSnapshotApi/DeleteDbClusterSnapshotRequest.cs` |
| `ActionDeleteDbClusterSnapshotRequest` | `src/AmazonDocumentdb/Models/ActionDeleteDbClusterSnapshotRequest.cs` |
| `DeleteDbClusterSnapshotError` | `src/AmazonDocumentdb/Errors/DeleteDbClusterSnapshotError.cs` |

### DescribeDbClusterSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterSnapshots(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterSnapshotsError>> DescribeDbClusterSnapshotsAsResult(DescribeDbClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterSnapshotsRequest` | `src/AmazonDocumentdb/Requests/DbClusterSnapshotApi/DescribeDbClusterSnapshotsRequest.cs` |
| `ActionDescribeDbClusterSnapshotsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbClusterSnapshotsRequest.cs` |
| `DescribeDbClusterSnapshotsError` | `src/AmazonDocumentdb/Errors/DescribeDbClusterSnapshotsError.cs` |

