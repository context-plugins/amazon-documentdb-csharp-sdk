<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClusterApi — operations

Accessor: `client.ClusterApi` · Source: `src/AmazonDocumentdb/Api/ClusterApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCluster

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateClusterOutput`
- **Result**: `Task<ApiResult<CreateClusterOutput, CreateClusterError>> CreateClusterAsResult(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClusterRequest` | `src/AmazonDocumentdb/Requests/ClusterApi/CreateClusterRequest.cs` |
| `ClusterRequest` | `src/AmazonDocumentdb/Models/ClusterRequest.cs` |
| `CreateClusterOutput` | `src/AmazonDocumentdb/Models/CreateClusterOutput.cs` |
| `CreateClusterError` | `src/AmazonDocumentdb/Errors/CreateClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDocumentdb/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### DeleteCluster

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `DeleteClusterOutput`
- **Result**: `Task<ApiResult<DeleteClusterOutput, DeleteClusterError>> DeleteClusterAsResult(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteClusterRequest` | `src/AmazonDocumentdb/Requests/ClusterApi/DeleteClusterRequest.cs` |
| `DeleteClusterOutput` | `src/AmazonDocumentdb/Models/DeleteClusterOutput.cs` |
| `DeleteClusterError` | `src/AmazonDocumentdb/Errors/DeleteClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### GetCluster

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCluster(GetClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `GetClusterOutput`
- **Result**: `Task<ApiResult<GetClusterOutput, GetClusterError>> GetClusterAsResult(GetClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClusterRequest` | `src/AmazonDocumentdb/Requests/ClusterApi/GetClusterRequest.cs` |
| `GetClusterOutput` | `src/AmazonDocumentdb/Models/GetClusterOutput.cs` |
| `GetClusterError` | `src/AmazonDocumentdb/Errors/GetClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### ListClusters

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListClustersOutput`
- **Result**: `Task<ApiResult<ListClustersOutput, ListClustersError>> ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersRequest` | `src/AmazonDocumentdb/Requests/ClusterApi/ListClustersRequest.cs` |
| `ListClustersOutput` | `src/AmazonDocumentdb/Models/ListClustersOutput.cs` |
| `ListClustersError` | `src/AmazonDocumentdb/Errors/ListClustersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### UpdateCluster

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCluster(UpdateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `UpdateClusterOutput`
- **Result**: `Task<ApiResult<UpdateClusterOutput, UpdateClusterError>> UpdateClusterAsResult(UpdateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterRequest` | `src/AmazonDocumentdb/Requests/ClusterApi/UpdateClusterRequest.cs` |
| `ClusterRequestUpdateCluster` | `src/AmazonDocumentdb/Models/ClusterRequestUpdateCluster.cs` |
| `UpdateClusterOutput` | `src/AmazonDocumentdb/Models/UpdateClusterOutput.cs` |
| `UpdateClusterError` | `src/AmazonDocumentdb/Errors/UpdateClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

