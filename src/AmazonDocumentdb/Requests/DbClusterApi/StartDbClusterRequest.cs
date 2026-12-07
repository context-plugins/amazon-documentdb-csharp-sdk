using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the StartDbCluster operation.
/// </summary>
public sealed record StartDbClusterRequest
{
    public required ActionStartDbClusterRequest Body { get; init; }
}
