<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClusterSnapshotApi — operations

Accessor: `client.ClusterSnapshotApi` · Source: `src/AmazonDocumentdb/Api/ClusterSnapshotApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateClusterSnapshot

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateClusterSnapshot(CreateClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateClusterSnapshotOutput`
- **Result**: `Task<ApiResult<CreateClusterSnapshotOutput, CreateClusterSnapshotError>> CreateClusterSnapshotAsResult(CreateClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/ClusterSnapshotApi/CreateClusterSnapshotRequest.cs` |
| `ClusterSnapshotRequest` | `src/AmazonDocumentdb/Models/ClusterSnapshotRequest.cs` |
| `CreateClusterSnapshotOutput` | `src/AmazonDocumentdb/Models/CreateClusterSnapshotOutput.cs` |
| `CreateClusterSnapshotError` | `src/AmazonDocumentdb/Errors/CreateClusterSnapshotError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDocumentdb/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### DeleteClusterSnapshot

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteClusterSnapshot(DeleteClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SnapshotArn`
- **Returns**: `DeleteClusterSnapshotOutput`
- **Result**: `Task<ApiResult<DeleteClusterSnapshotOutput, DeleteClusterSnapshotError>> DeleteClusterSnapshotAsResult(DeleteClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/ClusterSnapshotApi/DeleteClusterSnapshotRequest.cs` |
| `DeleteClusterSnapshotOutput` | `src/AmazonDocumentdb/Models/DeleteClusterSnapshotOutput.cs` |
| `DeleteClusterSnapshotError` | `src/AmazonDocumentdb/Errors/DeleteClusterSnapshotError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### GetClusterSnapshot

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetClusterSnapshot(GetClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SnapshotArn`
- **Returns**: `GetClusterSnapshotOutput`
- **Result**: `Task<ApiResult<GetClusterSnapshotOutput, GetClusterSnapshotError>> GetClusterSnapshotAsResult(GetClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/ClusterSnapshotApi/GetClusterSnapshotRequest.cs` |
| `GetClusterSnapshotOutput` | `src/AmazonDocumentdb/Models/GetClusterSnapshotOutput.cs` |
| `GetClusterSnapshotError` | `src/AmazonDocumentdb/Errors/GetClusterSnapshotError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### ListClusterSnapshots

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListClusterSnapshots(ListClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clusterArn` ← `ClusterArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `snapshotType` ← `SnapshotType`
- **Returns**: `ListClusterSnapshotsOutput`
- **Result**: `Task<ApiResult<ListClusterSnapshotsOutput, ListClusterSnapshotsError>> ListClusterSnapshotsAsResult(ListClusterSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClusterSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClusterSnapshotsRequest` | `src/AmazonDocumentdb/Requests/ClusterSnapshotApi/ListClusterSnapshotsRequest.cs` |
| `ListClusterSnapshotsOutput` | `src/AmazonDocumentdb/Models/ListClusterSnapshotsOutput.cs` |
| `ListClusterSnapshotsError` | `src/AmazonDocumentdb/Errors/ListClusterSnapshotsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

