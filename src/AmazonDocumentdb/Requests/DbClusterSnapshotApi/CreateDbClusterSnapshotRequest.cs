using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterSnapshotApi;

/// <summary>
/// The inputs of the CreateDbClusterSnapshot operation.
/// </summary>
public sealed record CreateDbClusterSnapshotRequest
{
    public required ActionCreateDbClusterSnapshotRequest Body { get; init; }
}
