namespace AmazonDocumentdb.Requests.ClusterSnapshotApi;

/// <summary>
/// The inputs of the DeleteClusterSnapshot operation.
/// </summary>
public sealed record DeleteClusterSnapshotRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster snapshot that is to be deleted.
    /// </summary>
    public required string SnapshotArn { get; init; }
}
