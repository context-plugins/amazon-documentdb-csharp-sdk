<!-- Generated file — do not edit; regenerated with the SDK. -->

# TagApi — operations

Accessor: `client.TagApi` · Source: `src/AmazonDocumentdb/Api/TagApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTagsToResource

- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsToResourceError>> AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToResourceRequest` | `src/AmazonDocumentdb/Requests/TagApi/AddTagsToResourceRequest.cs` |
| `ActionAddTagsToResourceRequest` | `src/AmazonDocumentdb/Models/ActionAddTagsToResourceRequest.cs` |
| `AddTagsToResourceError` | `src/AmazonDocumentdb/Errors/AddTagsToResourceError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonDocumentdb/Requests/TagApi/ListTagsForResourceRequest.cs` |
| `ActionListTagsForResourceRequest` | `src/AmazonDocumentdb/Models/ActionListTagsForResourceRequest.cs` |
| `ListTagsForResourceError` | `src/AmazonDocumentdb/Errors/ListTagsForResourceError.cs` |

### ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApi

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApi(ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError>> ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiAsResult(ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest` | `src/AmazonDocumentdb/Requests/TagApi/ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonDocumentdb/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError` | `src/AmazonDocumentdb/Errors/ListTagsForResourceAmazonDocumentDbWithMongoDbCompatibilityTagApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### RemoveTagsFromResource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsFromResourceError>> RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromResourceRequest` | `src/AmazonDocumentdb/Requests/TagApi/RemoveTagsFromResourceRequest.cs` |
| `ActionRemoveTagsFromResourceRequest` | `src/AmazonDocumentdb/Models/ActionRemoveTagsFromResourceRequest.cs` |
| `RemoveTagsFromResourceError` | `src/AmazonDocumentdb/Errors/RemoveTagsFromResourceError.cs` |

### TagResource

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonDocumentdb/Requests/TagApi/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonDocumentdb/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonDocumentdb/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### UntagResource

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonDocumentdb/Requests/TagApi/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonDocumentdb/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

