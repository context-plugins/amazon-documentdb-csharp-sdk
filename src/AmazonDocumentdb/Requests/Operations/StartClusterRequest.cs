namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the StartCluster operation.
/// </summary>
public sealed record StartClusterRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
