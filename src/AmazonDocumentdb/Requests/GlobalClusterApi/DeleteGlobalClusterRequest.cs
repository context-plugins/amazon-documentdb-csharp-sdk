using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.GlobalClusterApi;

/// <summary>
/// The inputs of the DeleteGlobalCluster operation.
/// </summary>
public sealed record DeleteGlobalClusterRequest
{
    public required ActionDeleteGlobalClusterRequest Body { get; init; }
}
