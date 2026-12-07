using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the ModifyDbCluster operation.
/// </summary>
public sealed record ModifyDbClusterRequest
{
    public required ActionModifyDbClusterRequest Body { get; init; }
}
