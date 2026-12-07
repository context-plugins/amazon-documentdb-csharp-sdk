using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the StopDbCluster operation.
/// </summary>
public sealed record StopDbClusterRequest
{
    public required ActionStopDbClusterRequest Body { get; init; }
}
