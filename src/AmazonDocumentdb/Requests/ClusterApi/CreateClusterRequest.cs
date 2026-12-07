using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.ClusterApi;

/// <summary>
/// The inputs of the CreateCluster operation.
/// </summary>
public sealed record CreateClusterRequest
{
    public ClusterRequest? Body { get; init; }
}
