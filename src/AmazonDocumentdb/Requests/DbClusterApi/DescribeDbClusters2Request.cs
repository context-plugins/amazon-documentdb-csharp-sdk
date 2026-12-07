using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbClusterApi;

/// <summary>
/// The inputs of the DescribeDbClusters2 operation.
/// </summary>
public sealed record DescribeDbClusters2Request
{
    public required ActionDescribeDbClustersRequest Body { get; init; }
}
