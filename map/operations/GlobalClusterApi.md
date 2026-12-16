<!-- Generated file — do not edit; regenerated with the SDK. -->

# GlobalClusterApi — operations

Accessor: `client.GlobalClusterApi` · Source: `src/AmazonDocumentdb/Api/GlobalClusterApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGlobalCluster(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateGlobalClusterError>> CreateGlobalClusterAsResult(CreateGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGlobalClusterRequest` | `src/AmazonDocumentdb/Requests/GlobalClusterApi/CreateGlobalClusterRequest.cs` |
| `ActionCreateGlobalClusterRequest` | `src/AmazonDocumentdb/Models/ActionCreateGlobalClusterRequest.cs` |
| `CreateGlobalClusterError` | `src/AmazonDocumentdb/Errors/CreateGlobalClusterError.cs` |

### DeleteGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGlobalCluster(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteGlobalClusterError>> DeleteGlobalClusterAsResult(DeleteGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGlobalClusterRequest` | `src/AmazonDocumentdb/Requests/GlobalClusterApi/DeleteGlobalClusterRequest.cs` |
| `ActionDeleteGlobalClusterRequest` | `src/AmazonDocumentdb/Models/ActionDeleteGlobalClusterRequest.cs` |
| `DeleteGlobalClusterError` | `src/AmazonDocumentdb/Errors/DeleteGlobalClusterError.cs` |

### DescribeGlobalClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGlobalClusters(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeGlobalClustersError>> DescribeGlobalClustersAsResult(DescribeGlobalClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGlobalClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGlobalClustersRequest` | `src/AmazonDocumentdb/Requests/GlobalClusterApi/DescribeGlobalClustersRequest.cs` |
| `ActionDescribeGlobalClustersRequest` | `src/AmazonDocumentdb/Models/ActionDescribeGlobalClustersRequest.cs` |
| `DescribeGlobalClustersError` | `src/AmazonDocumentdb/Errors/DescribeGlobalClustersError.cs` |

### ModifyGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyGlobalCluster(ModifyGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyGlobalClusterError>> ModifyGlobalClusterAsResult(ModifyGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyGlobalClusterRequest` | `src/AmazonDocumentdb/Requests/GlobalClusterApi/ModifyGlobalClusterRequest.cs` |
| `ActionModifyGlobalClusterRequest` | `src/AmazonDocumentdb/Models/ActionModifyGlobalClusterRequest.cs` |
| `ModifyGlobalClusterError` | `src/AmazonDocumentdb/Errors/ModifyGlobalClusterError.cs` |

