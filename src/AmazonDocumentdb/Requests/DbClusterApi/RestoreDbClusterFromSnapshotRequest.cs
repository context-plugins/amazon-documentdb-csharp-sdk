using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the RestoreDbClusterFromSnapshot operation.
/// </summary>
public sealed record RestoreDbClusterFromSnapshotRequest
{
    public required ActionRestoreDbClusterFromSnapshotRequest Body { get; init; }
}
