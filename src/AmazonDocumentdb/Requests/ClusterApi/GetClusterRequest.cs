namespace AmazonDocumentdb.Requests.ClusterApi;

/// <summary>
/// The inputs of the GetCluster operation.
/// </summary>
public sealed record GetClusterRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
