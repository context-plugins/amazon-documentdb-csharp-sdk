namespace AmazonDocumentdb.Requests.ClusterSnapshotApi;

/// <summary>
/// The inputs of the GetClusterSnapshot operation.
/// </summary>
public sealed record GetClusterSnapshotRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster snapshot.
    /// </summary>
    public required string SnapshotArn { get; init; }
}
