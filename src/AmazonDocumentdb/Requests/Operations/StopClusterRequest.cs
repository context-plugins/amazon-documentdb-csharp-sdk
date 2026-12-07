namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the StopCluster operation.
/// </summary>
public sealed record StopClusterRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster.
    /// </summary>
    public required string ClusterArn { get; init; }
}
