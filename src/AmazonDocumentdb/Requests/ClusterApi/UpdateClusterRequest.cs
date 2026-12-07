using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.ClusterApi;

/// <summary>
/// The inputs of the UpdateCluster operation.
/// </summary>
public sealed record UpdateClusterRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster.
    /// </summary>
    public required string ClusterArn { get; init; }

    public ClusterRequestUpdateCluster? Body { get; init; }
}
