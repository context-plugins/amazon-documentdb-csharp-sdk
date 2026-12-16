<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbClusterParameterGroupApi — operations

Accessor: `client.DbClusterParameterGroupApi` · Source: `src/AmazonDocumentdb/Api/DbClusterParameterGroupApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbClusterParameterGroup(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbClusterParameterGroupError>> CreateDbClusterParameterGroupAsResult(CreateDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbClusterParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/CreateDbClusterParameterGroupRequest.cs` |
| `ActionCreateDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Models/ActionCreateDbClusterParameterGroupRequest.cs` |
| `CreateDbClusterParameterGroupError` | `src/AmazonDocumentdb/Errors/CreateDbClusterParameterGroupError.cs` |

### DeleteDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbClusterParameterGroup(DeleteDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbClusterParameterGroupError>> DeleteDbClusterParameterGroupAsResult(DeleteDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbClusterParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/DeleteDbClusterParameterGroupRequest.cs` |
| `ActionDeleteDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Models/ActionDeleteDbClusterParameterGroupRequest.cs` |
| `DeleteDbClusterParameterGroupError` | `src/AmazonDocumentdb/Errors/DeleteDbClusterParameterGroupError.cs` |

### DescribeDbClusterParameterGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterParameterGroups(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterParameterGroupsError>> DescribeDbClusterParameterGroupsAsResult(DescribeDbClusterParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterParameterGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterParameterGroupsRequest` | `src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/DescribeDbClusterParameterGroupsRequest.cs` |
| `ActionDescribeDbClusterParameterGroupsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbClusterParameterGroupsRequest.cs` |
| `DescribeDbClusterParameterGroupsError` | `src/AmazonDocumentdb/Errors/DescribeDbClusterParameterGroupsError.cs` |

### ModifyDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbClusterParameterGroup(ModifyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbClusterParameterGroupError>> ModifyDbClusterParameterGroupAsResult(ModifyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbClusterParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/ModifyDbClusterParameterGroupRequest.cs` |
| `ActionModifyDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Models/ActionModifyDbClusterParameterGroupRequest.cs` |
| `ModifyDbClusterParameterGroupError` | `src/AmazonDocumentdb/Errors/ModifyDbClusterParameterGroupError.cs` |

### ResetDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ResetDbClusterParameterGroup(ResetDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ResetDbClusterParameterGroupError>> ResetDbClusterParameterGroupAsResult(ResetDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetDbClusterParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Requests/DbClusterParameterGroupApi/ResetDbClusterParameterGroupRequest.cs` |
| `ActionResetDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Models/ActionResetDbClusterParameterGroupRequest.cs` |
| `ResetDbClusterParameterGroupError` | `src/AmazonDocumentdb/Errors/ResetDbClusterParameterGroupError.cs` |

