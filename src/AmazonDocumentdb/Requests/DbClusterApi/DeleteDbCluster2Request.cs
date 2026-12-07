using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the DeleteDbCluster2 operation.
/// </summary>
public sealed record DeleteDbCluster2Request
{
    public required ActionDeleteDbClusterRequest Body { get; init; }
}
