using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.ClusterSnapshotApi;

/// <summary>
/// The inputs of the CreateClusterSnapshot operation.
/// </summary>
public sealed record CreateClusterSnapshotRequest
{
    public ClusterSnapshotRequest? Body { get; init; }
}
