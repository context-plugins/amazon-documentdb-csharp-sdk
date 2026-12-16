<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDocumentdb/Api/Operations.cs` · 32 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddSourceIdentifierToSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `AddSourceIdentifierToSubscription(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddSourceIdentifierToSubscriptionError>> AddSourceIdentifierToSubscriptionAsResult(AddSourceIdentifierToSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddSourceIdentifierToSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddSourceIdentifierToSubscriptionRequest` | `src/AmazonDocumentdb/Requests/Operations/AddSourceIdentifierToSubscriptionRequest.cs` |
| `ActionAddSourceIdentifierToSubscriptionRequest` | `src/AmazonDocumentdb/Models/ActionAddSourceIdentifierToSubscriptionRequest.cs` |
| `AddSourceIdentifierToSubscriptionError` | `src/AmazonDocumentdb/Errors/AddSourceIdentifierToSubscriptionError.cs` |

### ApplyPendingMaintenanceAction

- **Auth**: `options.Sigv4`
- **Signature**: `ApplyPendingMaintenanceAction(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ApplyPendingMaintenanceActionError>> ApplyPendingMaintenanceActionAsResult(ApplyPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ApplyPendingMaintenanceActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApplyPendingMaintenanceActionRequest` | `src/AmazonDocumentdb/Requests/Operations/ApplyPendingMaintenanceActionRequest.cs` |
| `ActionApplyPendingMaintenanceActionRequest` | `src/AmazonDocumentdb/Models/ActionApplyPendingMaintenanceActionRequest.cs` |
| `ApplyPendingMaintenanceActionError` | `src/AmazonDocumentdb/Errors/ApplyPendingMaintenanceActionError.cs` |

### ApplyPendingMaintenanceAction1

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ApplyPendingMaintenanceAction1(ApplyPendingMaintenanceAction1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApplyPendingMaintenanceActionOutput`
- **Result**: `Task<ApiResult<ApplyPendingMaintenanceActionOutput, ApplyPendingMaintenanceAction1Error>> ApplyPendingMaintenanceAction1AsResult(ApplyPendingMaintenanceAction1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ApplyPendingMaintenanceAction1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApplyPendingMaintenanceAction1Request` | `src/AmazonDocumentdb/Requests/Operations/ApplyPendingMaintenanceAction1Request.cs` |
| `PendingActionRequest` | `src/AmazonDocumentdb/Models/PendingActionRequest.cs` |
| `ApplyPendingMaintenanceActionOutput` | `src/AmazonDocumentdb/Models/ApplyPendingMaintenanceActionOutput.cs` |
| `ApplyPendingMaintenanceAction1Error` | `src/AmazonDocumentdb/Errors/ApplyPendingMaintenanceAction1Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### CopyClusterSnapshot

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CopyClusterSnapshot(CopyClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SnapshotArn`
- **Returns**: `CopyClusterSnapshotOutput`
- **Result**: `Task<ApiResult<CopyClusterSnapshotOutput, CopyClusterSnapshotError>> CopyClusterSnapshotAsResult(CopyClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/Operations/CopyClusterSnapshotRequest.cs` |
| `ClusterSnapshotCopyRequest` | `src/AmazonDocumentdb/Models/ClusterSnapshotCopyRequest.cs` |
| `CopyClusterSnapshotOutput` | `src/AmazonDocumentdb/Models/CopyClusterSnapshotOutput.cs` |
| `CopyClusterSnapshotError` | `src/AmazonDocumentdb/Errors/CopyClusterSnapshotError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDocumentdb/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### CopyDbClusterParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CopyDbClusterParameterGroup(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyDbClusterParameterGroupError>> CopyDbClusterParameterGroupAsResult(CopyDbClusterParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyDbClusterParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Requests/Operations/CopyDbClusterParameterGroupRequest.cs` |
| `ActionCopyDbClusterParameterGroupRequest` | `src/AmazonDocumentdb/Models/ActionCopyDbClusterParameterGroupRequest.cs` |
| `CopyDbClusterParameterGroupError` | `src/AmazonDocumentdb/Errors/CopyDbClusterParameterGroupError.cs` |

### CopyDbClusterSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CopyDbClusterSnapshot(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyDbClusterSnapshotError>> CopyDbClusterSnapshotAsResult(CopyDbClusterSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyDbClusterSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyDbClusterSnapshotRequest` | `src/AmazonDocumentdb/Requests/Operations/CopyDbClusterSnapshotRequest.cs` |
| `ActionCopyDbClusterSnapshotRequest` | `src/AmazonDocumentdb/Models/ActionCopyDbClusterSnapshotRequest.cs` |
| `CopyDbClusterSnapshotError` | `src/AmazonDocumentdb/Errors/CopyDbClusterSnapshotError.cs` |

### DeleteDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDbInstance(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDbInstanceError>> DeleteDbInstanceAsResult(DeleteDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDbInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDbInstanceRequest` | `src/AmazonDocumentdb/Requests/Operations/DeleteDbInstanceRequest.cs` |
| `ActionDeleteDbInstanceRequest` | `src/AmazonDocumentdb/Models/ActionDeleteDbInstanceRequest.cs` |
| `DeleteDbInstanceError` | `src/AmazonDocumentdb/Errors/DeleteDbInstanceError.cs` |

### DescribeCertificates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCertificates(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCertificatesError>> DescribeCertificatesAsResult(DescribeCertificatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCertificatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCertificatesRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeCertificatesRequest.cs` |
| `ActionDescribeCertificatesRequest` | `src/AmazonDocumentdb/Models/ActionDescribeCertificatesRequest.cs` |
| `DescribeCertificatesError` | `src/AmazonDocumentdb/Errors/DescribeCertificatesError.cs` |

### DescribeDbClusterParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterParameters(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterParametersError>> DescribeDbClusterParametersAsResult(DescribeDbClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterParametersRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeDbClusterParametersRequest.cs` |
| `ActionDescribeDbClusterParametersRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbClusterParametersRequest.cs` |
| `DescribeDbClusterParametersError` | `src/AmazonDocumentdb/Errors/DescribeDbClusterParametersError.cs` |

### DescribeDbClusterSnapshotAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbClusterSnapshotAttributes(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDbClusterSnapshotAttributesError>> DescribeDbClusterSnapshotAttributesAsResult(DescribeDbClusterSnapshotAttributesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDbClusterSnapshotAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDbClusterSnapshotAttributesRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeDbClusterSnapshotAttributesRequest.cs` |
| `ActionDescribeDbClusterSnapshotAttributesRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbClusterSnapshotAttributesRequest.cs` |
| `DescribeDbClusterSnapshotAttributesError` | `src/AmazonDocumentdb/Errors/DescribeDbClusterSnapshotAttributesError.cs` |

### DescribeDbEngineVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDbEngineVersions(DescribeDbEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeDbEngineVersionsAsResult(DescribeDbEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDbEngineVersionsRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeDbEngineVersionsRequest.cs` |
| `ActionDescribeDbEngineVersionsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeDbEngineVersionsRequest.cs` |

### DescribeEngineDefaultClusterParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEngineDefaultClusterParameters(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEngineDefaultClusterParametersAsResult(DescribeEngineDefaultClusterParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEngineDefaultClusterParametersRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeEngineDefaultClusterParametersRequest.cs` |
| `ActionDescribeEngineDefaultClusterParametersRequest` | `src/AmazonDocumentdb/Models/ActionDescribeEngineDefaultClusterParametersRequest.cs` |

### DescribeEventCategories

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventCategories(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEventCategoriesAsResult(DescribeEventCategoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEventCategoriesRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeEventCategoriesRequest.cs` |
| `ActionDescribeEventCategoriesRequest` | `src/AmazonDocumentdb/Models/ActionDescribeEventCategoriesRequest.cs` |

### DescribeEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEventsAsResult(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEventsRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeEventsRequest.cs` |
| `ActionDescribeEventsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeEventsRequest.cs` |

### DescribeOrderableDbInstanceOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrderableDbInstanceOptions(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeOrderableDbInstanceOptionsAsResult(DescribeOrderableDbInstanceOptionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeOrderableDbInstanceOptionsRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeOrderableDbInstanceOptionsRequest.cs` |
| `ActionDescribeOrderableDbInstanceOptionsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeOrderableDbInstanceOptionsRequest.cs` |

### DescribePendingMaintenanceActions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePendingMaintenanceActions(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribePendingMaintenanceActionsError>> DescribePendingMaintenanceActionsAsResult(DescribePendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePendingMaintenanceActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePendingMaintenanceActionsRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribePendingMaintenanceActionsRequest.cs` |
| `ActionDescribePendingMaintenanceActionsRequest` | `src/AmazonDocumentdb/Models/ActionDescribePendingMaintenanceActionsRequest.cs` |
| `DescribePendingMaintenanceActionsError` | `src/AmazonDocumentdb/Errors/DescribePendingMaintenanceActionsError.cs` |

### DescribeServerlessV2PlatformVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServerlessV2PlatformVersions(DescribeServerlessV2PlatformVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeServerlessV2PlatformVersionsAsResult(DescribeServerlessV2PlatformVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeServerlessV2PlatformVersionsRequest` | `src/AmazonDocumentdb/Requests/Operations/DescribeServerlessV2PlatformVersionsRequest.cs` |
| `ActionDescribeServerlessV2PlatformVersionsRequest` | `src/AmazonDocumentdb/Models/ActionDescribeServerlessV2PlatformVersionsRequest.cs` |

### FailoverDbCluster

- **Auth**: `options.Sigv4`
- **Signature**: `FailoverDbCluster(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, FailoverDbClusterError>> FailoverDbClusterAsResult(FailoverDbClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FailoverDbClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FailoverDbClusterRequest` | `src/AmazonDocumentdb/Requests/Operations/FailoverDbClusterRequest.cs` |
| `ActionFailoverDbClusterRequest` | `src/AmazonDocumentdb/Models/ActionFailoverDbClusterRequest.cs` |
| `FailoverDbClusterError` | `src/AmazonDocumentdb/Errors/FailoverDbClusterError.cs` |

### FailoverGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `FailoverGlobalCluster(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, FailoverGlobalClusterError>> FailoverGlobalClusterAsResult(FailoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FailoverGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FailoverGlobalClusterRequest` | `src/AmazonDocumentdb/Requests/Operations/FailoverGlobalClusterRequest.cs` |
| `ActionFailoverGlobalClusterRequest` | `src/AmazonDocumentdb/Models/ActionFailoverGlobalClusterRequest.cs` |
| `FailoverGlobalClusterError` | `src/AmazonDocumentdb/Errors/FailoverGlobalClusterError.cs` |

### GetPendingMaintenanceAction

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPendingMaintenanceAction(GetPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `GetPendingMaintenanceActionOutput`
- **Result**: `Task<ApiResult<GetPendingMaintenanceActionOutput, GetPendingMaintenanceActionError>> GetPendingMaintenanceActionAsResult(GetPendingMaintenanceActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPendingMaintenanceActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPendingMaintenanceActionRequest` | `src/AmazonDocumentdb/Requests/Operations/GetPendingMaintenanceActionRequest.cs` |
| `GetPendingMaintenanceActionOutput` | `src/AmazonDocumentdb/Models/GetPendingMaintenanceActionOutput.cs` |
| `GetPendingMaintenanceActionError` | `src/AmazonDocumentdb/Errors/GetPendingMaintenanceActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### ListClusterSnapshots2

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListClusterSnapshots2(ListClusterSnapshots2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `clusterArn` ← `ClusterArn`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `snapshotType` ← `SnapshotType`
- **Returns**: `ListClusterSnapshotsOutput`
- **Result**: `Task<ApiResult<ListClusterSnapshotsOutput, ListClusterSnapshots2Error>> ListClusterSnapshots2AsResult(ListClusterSnapshots2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClusterSnapshots2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClusterSnapshots2Request` | `src/AmazonDocumentdb/Requests/Operations/ListClusterSnapshots2Request.cs` |
| `ListClusterSnapshotsOutput` | `src/AmazonDocumentdb/Models/ListClusterSnapshotsOutput.cs` |
| `ListClusterSnapshots2Error` | `src/AmazonDocumentdb/Errors/ListClusterSnapshots2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### ListClusters2

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters2(ListClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListClustersOutput`
- **Result**: `Task<ApiResult<ListClustersOutput, ListClusters2Error>> ListClusters2AsResult(ListClusters2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClusters2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClusters2Request` | `src/AmazonDocumentdb/Requests/Operations/ListClusters2Request.cs` |
| `ListClustersOutput` | `src/AmazonDocumentdb/Models/ListClustersOutput.cs` |
| `ListClusters2Error` | `src/AmazonDocumentdb/Errors/ListClusters2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### ListPendingMaintenanceActions

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPendingMaintenanceActions(ListPendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPendingMaintenanceActionsOutput`
- **Result**: `Task<ApiResult<ListPendingMaintenanceActionsOutput, ListPendingMaintenanceActionsError>> ListPendingMaintenanceActionsAsResult(ListPendingMaintenanceActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPendingMaintenanceActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPendingMaintenanceActionsRequest` | `src/AmazonDocumentdb/Requests/Operations/ListPendingMaintenanceActionsRequest.cs` |
| `ListPendingMaintenanceActionsOutput` | `src/AmazonDocumentdb/Models/ListPendingMaintenanceActionsOutput.cs` |
| `ListPendingMaintenanceActionsError` | `src/AmazonDocumentdb/Errors/ListPendingMaintenanceActionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### ModifyDbClusterSnapshotAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbClusterSnapshotAttribute(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbClusterSnapshotAttributeError>> ModifyDbClusterSnapshotAttributeAsResult(ModifyDbClusterSnapshotAttributeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbClusterSnapshotAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbClusterSnapshotAttributeRequest` | `src/AmazonDocumentdb/Requests/Operations/ModifyDbClusterSnapshotAttributeRequest.cs` |
| `ActionModifyDbClusterSnapshotAttributeRequest` | `src/AmazonDocumentdb/Models/ActionModifyDbClusterSnapshotAttributeRequest.cs` |
| `ModifyDbClusterSnapshotAttributeError` | `src/AmazonDocumentdb/Errors/ModifyDbClusterSnapshotAttributeError.cs` |

### ModifyDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyDbInstance(ModifyDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyDbInstanceError>> ModifyDbInstanceAsResult(ModifyDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyDbInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyDbInstanceRequest` | `src/AmazonDocumentdb/Requests/Operations/ModifyDbInstanceRequest.cs` |
| `ActionModifyDbInstanceRequest` | `src/AmazonDocumentdb/Models/ActionModifyDbInstanceRequest.cs` |
| `ModifyDbInstanceError` | `src/AmazonDocumentdb/Errors/ModifyDbInstanceError.cs` |

### RebootDbInstance

- **Auth**: `options.Sigv4`
- **Signature**: `RebootDbInstance(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RebootDbInstanceError>> RebootDbInstanceAsResult(RebootDbInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebootDbInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootDbInstanceRequest` | `src/AmazonDocumentdb/Requests/Operations/RebootDbInstanceRequest.cs` |
| `ActionRebootDbInstanceRequest` | `src/AmazonDocumentdb/Models/ActionRebootDbInstanceRequest.cs` |
| `RebootDbInstanceError` | `src/AmazonDocumentdb/Errors/RebootDbInstanceError.cs` |

### RemoveFromGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveFromGlobalCluster(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveFromGlobalClusterError>> RemoveFromGlobalClusterAsResult(RemoveFromGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveFromGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveFromGlobalClusterRequest` | `src/AmazonDocumentdb/Requests/Operations/RemoveFromGlobalClusterRequest.cs` |
| `ActionRemoveFromGlobalClusterRequest` | `src/AmazonDocumentdb/Models/ActionRemoveFromGlobalClusterRequest.cs` |
| `RemoveFromGlobalClusterError` | `src/AmazonDocumentdb/Errors/RemoveFromGlobalClusterError.cs` |

### RemoveSourceIdentifierFromSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveSourceIdentifierFromSubscription(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveSourceIdentifierFromSubscriptionError>> RemoveSourceIdentifierFromSubscriptionAsResult(RemoveSourceIdentifierFromSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveSourceIdentifierFromSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveSourceIdentifierFromSubscriptionRequest` | `src/AmazonDocumentdb/Requests/Operations/RemoveSourceIdentifierFromSubscriptionRequest.cs` |
| `ActionRemoveSourceIdentifierFromSubscriptionRequest` | `src/AmazonDocumentdb/Models/ActionRemoveSourceIdentifierFromSubscriptionRequest.cs` |
| `RemoveSourceIdentifierFromSubscriptionError` | `src/AmazonDocumentdb/Errors/RemoveSourceIdentifierFromSubscriptionError.cs` |

### RestoreClusterFromSnapshot

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RestoreClusterFromSnapshot(RestoreClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SnapshotArn`
- **Returns**: `RestoreClusterFromSnapshotOutput`
- **Result**: `Task<ApiResult<RestoreClusterFromSnapshotOutput, RestoreClusterFromSnapshotError>> RestoreClusterFromSnapshotAsResult(RestoreClusterFromSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RestoreClusterFromSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreClusterFromSnapshotRequest` | `src/AmazonDocumentdb/Requests/Operations/RestoreClusterFromSnapshotRequest.cs` |
| `ClusterSnapshotRestoreRequest` | `src/AmazonDocumentdb/Models/ClusterSnapshotRestoreRequest.cs` |
| `RestoreClusterFromSnapshotOutput` | `src/AmazonDocumentdb/Models/RestoreClusterFromSnapshotOutput.cs` |
| `RestoreClusterFromSnapshotError` | `src/AmazonDocumentdb/Errors/RestoreClusterFromSnapshotError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDocumentdb/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDocumentdb/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### StartCluster

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartCluster(StartClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `StartClusterOutput`
- **Result**: `Task<ApiResult<StartClusterOutput, StartClusterError>> StartClusterAsResult(StartClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartClusterRequest` | `src/AmazonDocumentdb/Requests/Operations/StartClusterRequest.cs` |
| `StartClusterOutput` | `src/AmazonDocumentdb/Models/StartClusterOutput.cs` |
| `StartClusterError` | `src/AmazonDocumentdb/Errors/StartClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### StopCluster

- **Server group**: `DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopCluster(StopClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClusterArn`
- **Returns**: `StopClusterOutput`
- **Result**: `Task<ApiResult<StopClusterOutput, StopClusterError>> StopClusterAsResult(StopClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopClusterRequest` | `src/AmazonDocumentdb/Requests/Operations/StopClusterRequest.cs` |
| `StopClusterOutput` | `src/AmazonDocumentdb/Models/StopClusterOutput.cs` |
| `StopClusterError` | `src/AmazonDocumentdb/Errors/StopClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonDocumentdb/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDocumentdb/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDocumentdb/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDocumentdb/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDocumentdb/Models/InternalServerException.cs` |

### SwitchoverGlobalCluster

- **Auth**: `options.Sigv4`
- **Signature**: `SwitchoverGlobalCluster(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SwitchoverGlobalClusterError>> SwitchoverGlobalClusterAsResult(SwitchoverGlobalClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SwitchoverGlobalClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SwitchoverGlobalClusterRequest` | `src/AmazonDocumentdb/Requests/Operations/SwitchoverGlobalClusterRequest.cs` |
| `ActionSwitchoverGlobalClusterRequest` | `src/AmazonDocumentdb/Models/ActionSwitchoverGlobalClusterRequest.cs` |
| `SwitchoverGlobalClusterError` | `src/AmazonDocumentdb/Errors/SwitchoverGlobalClusterError.cs` |

