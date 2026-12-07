using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.GlobalClusterApi;

/// <summary>
/// The inputs of the CreateGlobalCluster operation.
/// </summary>
public sealed record CreateGlobalClusterRequest
{
    public required ActionCreateGlobalClusterRequest Body { get; init; }
}
