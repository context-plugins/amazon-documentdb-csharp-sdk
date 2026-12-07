using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterSnapshotApi;

/// <summary>
/// The inputs of the DeleteDbClusterSnapshot operation.
/// </summary>
public sealed record DeleteDbClusterSnapshotRequest
{
    public required ActionDeleteDbClusterSnapshotRequest Body { get; init; }
}
