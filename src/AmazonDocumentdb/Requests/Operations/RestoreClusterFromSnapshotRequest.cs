using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the RestoreClusterFromSnapshot operation.
/// </summary>
public sealed record RestoreClusterFromSnapshotRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster snapshot.
    /// </summary>
    public required string SnapshotArn { get; init; }

    public ClusterSnapshotRestoreRequest? Body { get; init; }
}
