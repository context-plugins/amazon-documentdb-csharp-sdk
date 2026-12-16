<!-- Generated file — do not edit; regenerated with the SDK. -->

# DbSubnetGroupApi — operations

Accessor: `client.DbSubnetGroupApi` · Source: `src/AmazonDocumentdb/Api/DbSubnetGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDbSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDbSubnetGroup(CreateDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDbSubnetGroupError>> CreateDbSubnetGroupAsResult(CreateDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDbSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDbSubnetGroupRequest` | `src/AmazonDocumentdb/Requests/DbSubnetGroupApi/CreateDbSubnetGroupRequest.cs` |
| `ActionCreateDbSubnetGroupRequest` | `src/AmazonDocumentdb/Models/ActionCreateDbSubnetGroupRequest.cs` |
| `CreateDbSubnetGroupError` | `src/AmazonDocumentdb/Errors/CreateDbSubnetGroupError.cs` |

### DeleteDbSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbSubnetGroup(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbSubnetGroupError>> DeleteDbSubnetGroupAsResult(DeleteDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbSubnetGroupRequest` | `src/AmazonDocumentdb/Requests/DbSubnetGroupApi/DeleteDbSubnetGroupRequest.cs` |
| `ActionDeleteDbSubnetGroupRequest` | `src/AmazonDocumentdb/Models/ActionDeleteDbSubnetGroupRequest.cs` |
| `DeleteDbSubnetGroupError` | `src/AmazonDocumentdb/Errors/DeleteDbSubnetGroupError.cs` |

### DescribeDbSubnetGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbSubnetGroups(DescribeDbSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbSubnetGroupsError>> DescribeDbSubnetGroupsAsResult(DescribeDbSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbSubnetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbSubnetGroupsRequest` | `src/AmazonDocumentdb/Requests/DbSubnetGroupApi/DescribeDbSubnetGroupsRequest.cs` |
| `ActionDescribeDbSubnetGroupsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbSubnetGroupsRequest.cs` |
| `DescribeDbSubnetGroupsError` | `src/AmazonDocumentdb/Errors/DescribeDbSubnetGroupsError.cs` |

### ModifyDbSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbSubnetGroup(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbSubnetGroupError>> ModifyDbSubnetGroupAsResult(ModifyDbSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbSubnetGroupRequest` | `src/AmazonDocumentdb/Requests/DbSubnetGroupApi/ModifyDbSubnetGroupRequest.cs` |
| `ActionModifyDbSubnetGroupRequest` | `src/AmazonDocumentdb/Models/ActionModifyDbSubnetGroupRequest.cs` |
| `ModifyDbSubnetGroupError` | `src/AmazonDocumentdb/Errors/ModifyDbSubnetGroupError.cs` |

