namespace AmazonDocumentdb.Requests.ClusterSnapshotApi;

/// <summary>
/// The inputs of the ListClusterSnapshots operation.
/// </summary>
public sealed record ListClusterSnapshotsRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster.
    /// </summary>
    public string? ClusterArn { get; init; }

    /// <summary>
    /// A pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond this token, up to the value specified by max-results. If there is no more data in the responce, the nextToken will not be returned.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of elastic cluster snapshot results to receive in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The type of cluster snapshots to be returned. You can specify one of the following values: automated - Return all cluster snapshots that Amazon DocumentDB has automatically created for your Amazon Web Services account. manual - Return all cluster snapshots that you have manually created for your Amazon Web Services account.
    /// </summary>
    public string? SnapshotType { get; init; }
}
