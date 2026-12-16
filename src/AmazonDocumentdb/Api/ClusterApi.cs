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
using AmazonDocumentdb.Requests.ClusterApi;

namespace AmazonDocumentdb.Api;

public sealed class ClusterApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ClusterApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateClusterOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new Amazon DocumentDB elastic cluster and returns its cluster structure.
    /// </remarks>
    public Task<CreateClusterOutput> CreateCluster(CreateClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateClusterOutput>(),
            CreateClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateClusterOutput"/> of <see cref="CreateClusterError"/> instance.</returns>
    /// <remarks>
    /// Creates a new Amazon DocumentDB elastic cluster and returns its cluster structure.
    /// </remarks>
    public Task<ApiResult<CreateClusterOutput, CreateClusterError>> CreateClusterAsResult(CreateClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateClusterOutput>(),
            CreateClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteClusterOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an elastic cluster.
    /// </remarks>
    public Task<DeleteClusterOutput> DeleteCluster(DeleteClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster/{clusterArn}"),
            [new TemplateParam("clusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteClusterOutput>(),
            DeleteClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteClusterOutput"/> of <see cref="DeleteClusterError"/> instance.</returns>
    /// <remarks>
    /// Delete an elastic cluster.
    /// </remarks>
    public Task<ApiResult<DeleteClusterOutput, DeleteClusterError>> DeleteClusterAsResult(DeleteClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster/{clusterArn}"),
            [new TemplateParam("clusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteClusterOutput>(),
            DeleteClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetClusterOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a specific elastic cluster.
    /// </remarks>
    public Task<GetClusterOutput> GetCluster(GetClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster/{clusterArn}"),
            [new TemplateParam("clusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterOutput>(),
            GetClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetClusterOutput"/> of <see cref="GetClusterError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a specific elastic cluster.
    /// </remarks>
    public Task<ApiResult<GetClusterOutput, GetClusterError>> GetClusterAsResult(GetClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster/{clusterArn}"),
            [new TemplateParam("clusterArn", request.ClusterArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetClusterOutput>(),
            GetClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListClustersOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClustersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about provisioned Amazon DocumentDB elastic clusters.
    /// </remarks>
    public Task<ListClustersOutput> ListClusters(ListClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/clusters"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClustersOutput>(),
            ListClustersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListClustersOutput"/> of <see cref="ListClustersError"/> instance.</returns>
    /// <remarks>
    /// Returns information about provisioned Amazon DocumentDB elastic clusters.
    /// </remarks>
    public Task<ApiResult<ListClustersOutput, ListClustersError>> ListClustersAsResult(ListClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/clusters"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListClustersOutput>(),
            ListClustersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateClusterOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateClusterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies an elastic cluster. This includes updating admin-username/password, upgrading the API version, and setting up a backup window and maintenance window
    /// </remarks>
    public Task<UpdateClusterOutput> UpdateCluster(UpdateClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster/{clusterArn}"),
            [new TemplateParam("clusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterOutput>(),
            UpdateClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateClusterOutput"/> of <see cref="UpdateClusterError"/> instance.</returns>
    /// <remarks>
    /// Modifies an elastic cluster. This includes updating admin-username/password, upgrading the API version, and setting up a backup window and maintenance window
    /// </remarks>
    public Task<ApiResult<UpdateClusterOutput, UpdateClusterError>> UpdateClusterAsResult(UpdateClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonDocumentDbWithMongoDbCompatibilityClusterApi("/cluster/{clusterArn}"),
            [new TemplateParam("clusterArn", request.ClusterArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateClusterOutput>(),
            UpdateClusterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
