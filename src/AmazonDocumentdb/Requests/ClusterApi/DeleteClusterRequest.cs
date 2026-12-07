namespace AmazonDocumentdb.Requests.ClusterApi;

/// <summary>
/// The inputs of the DeleteCluster operation.
/// </summary>
public sealed record DeleteClusterRequest
{
    /// <summary>
    /// The ARN identifier of the elastic cluster that is to be deleted.
    /// </summary>
    public required string ClusterArn { get; init; }
}
