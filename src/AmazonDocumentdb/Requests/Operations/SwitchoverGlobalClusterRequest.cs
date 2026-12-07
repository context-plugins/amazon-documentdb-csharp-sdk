using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the SwitchoverGlobalCluster operation.
/// </summary>
public sealed record SwitchoverGlobalClusterRequest
{
    public required ActionSwitchoverGlobalClusterRequest Body { get; init; }
}
