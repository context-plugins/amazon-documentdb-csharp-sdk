using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the CopyClusterSnapshot operation.
/// </summary>
public sealed record CopyClusterSnapshotRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) identifier of the elastic cluster snapshot.
    /// </summary>
    public required string SnapshotArn { get; init; }

    public ClusterSnapshotCopyRequest? Body { get; init; }
}
