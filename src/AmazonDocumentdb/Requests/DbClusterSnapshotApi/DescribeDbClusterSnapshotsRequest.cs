using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterSnapshotApi;

/// <summary>
/// The inputs of the DescribeDbClusterSnapshots operation.
/// </summary>
public sealed record DescribeDbClusterSnapshotsRequest
{
    public required ActionDescribeDbClusterSnapshotsRequest Body { get; init; }
}
