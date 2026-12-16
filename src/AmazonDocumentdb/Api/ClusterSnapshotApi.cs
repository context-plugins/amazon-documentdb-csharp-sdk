using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonDocumentdb.Core;
using AmazonDocumentdb.Core.Exceptions;
using AmazonDocumentdb.Core.Models;
using AmazonDocumentdb.Core.Request;
using AmazonDocumentdb.Core.Response;
using AmazonDocumentdb.Errors;
using AmazonDocumentdb.Models;
using AmazonDocumentdb.Requests.ClusterSnapshotApi;

namespace AmazonDocumentdb.Api;

public sealed class ClusterSnapshotApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ClusterSnapshotApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateClusterSnapshotOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateClusterSnapshotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a snapshot of an elastic cluster.
    /// </remarks>
    public Task<CreateClusterSnapshotOutput> CreateClusterSnapshot(CreateClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshot"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateClusterSnapshotOutput>(),
            CreateClusterSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateClusterSnapshotOutput"/> of <see cref="CreateClusterSnapshotError"/> instance.</returns>
    /// <remarks>
    /// Creates a snapshot of an elastic cluster.
    /// </remarks>
    public Task<ApiResult<CreateClusterSnapshotOutput, CreateClusterSnapshotError>> CreateClusterSnapshotAsResult(CreateClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshot"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateClusterSnapshotOutput>(),
            CreateClusterSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteClusterSnapshotOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteClusterSnapshotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an elastic cluster snapshot.
    /// </remarks>
    public Task<DeleteClusterSnapshotOutput> DeleteClusterSnapshot(DeleteClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshot/{snapshotArn}"),
            [new TemplateParam("snapshotArn", request.SnapshotArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteClusterSnapshotOutput>(),
            DeleteClusterSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteClusterSnapshotOutput"/> of <see cref="DeleteClusterSnapshotError"/> instance.</returns>
    /// <remarks>
    /// Delete an elastic cluster snapshot.
    /// </remarks>
    public Task<ApiResult<DeleteClusterSnapshotOutput, DeleteClusterSnapshotError>> DeleteClusterSnapshotAsResult(DeleteClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshot/{snapshotArn}"),
            [new TemplateParam("snapshotArn", request.SnapshotArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteClusterSnapshotOutput>(),
            DeleteClusterSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClusterSnapshotOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClusterSnapshotError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a specific elastic cluster snapshot
    /// </remarks>
    public Task<GetClusterSnapshotOutput> GetClusterSnapshot(GetClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshot/{snapshotArn}"),
            [new TemplateParam("snapshotArn", request.SnapshotArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterSnapshotOutput>(),
            GetClusterSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster Snapshot
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetClusterSnapshotOutput"/> of <see cref="GetClusterSnapshotError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a specific elastic cluster snapshot
    /// </remarks>
    public Task<ApiResult<GetClusterSnapshotOutput, GetClusterSnapshotError>> GetClusterSnapshotAsResult(GetClusterSnapshotRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshot/{snapshotArn}"),
            [new TemplateParam("snapshotArn", request.SnapshotArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterSnapshotOutput>(),
            GetClusterSnapshotError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cluster Snapshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClusterSnapshotsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClusterSnapshotsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about snapshots for a specified elastic cluster.
    /// </remarks>
    public Task<ListClusterSnapshotsOutput> ListClusterSnapshots(ListClusterSnapshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshots"),
            [],
            [
                new Param("clusterArn", request.ClusterArn),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("snapshotType", request.SnapshotType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClusterSnapshotsOutput>(),
            ListClusterSnapshotsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cluster Snapshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListClusterSnapshotsOutput"/> of <see cref="ListClusterSnapshotsError"/> instance.</returns>
    /// <remarks>
    /// Returns information about snapshots for a specified elastic cluster.
    /// </remarks>
    public Task<ApiResult<ListClusterSnapshotsOutput, ListClusterSnapshotsError>> ListClusterSnapshotsAsResult(ListClusterSnapshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster-snapshots"),
            [],
            [
                new Param("clusterArn", request.ClusterArn),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("snapshotType", request.SnapshotType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClusterSnapshotsOutput>(),
            ListClusterSnapshotsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
