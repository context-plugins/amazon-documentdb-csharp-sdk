using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.GlobalClusterApi;

/// <summary>
/// The inputs of the ModifyGlobalCluster operation.
/// </summary>
public sealed record ModifyGlobalClusterRequest
{
    public required ActionModifyGlobalClusterRequest Body { get; init; }
}
