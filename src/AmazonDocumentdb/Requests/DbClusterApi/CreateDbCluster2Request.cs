using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the CreateDbCluster2 operation.
/// </summary>
public sealed record CreateDbCluster2Request
{
    public required ActionCreateDbClusterRequest Body { get; init; }
}
