using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDbClusterSnapshotAttributes operation.
/// </summary>
public sealed record DescribeDbClusterSnapshotAttributesRequest
{
    public required ActionDescribeDbClusterSnapshotAttributesRequest Body { get; init; }
}
