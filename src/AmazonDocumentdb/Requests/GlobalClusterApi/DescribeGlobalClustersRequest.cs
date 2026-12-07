using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.GlobalClusterApi;

/// <summary>
/// The inputs of the DescribeGlobalClusters operation.
/// </summary>
public sealed record DescribeGlobalClustersRequest
{
    public required ActionDescribeGlobalClustersRequest Body { get; init; }
}
