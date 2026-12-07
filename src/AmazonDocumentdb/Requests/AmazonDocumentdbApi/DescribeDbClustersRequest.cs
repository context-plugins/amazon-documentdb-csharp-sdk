using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.AmazonDocumentdbApi;

/// <summary>
/// The inputs of the DescribeDbClusters operation.
/// </summary>
public sealed record DescribeDbClustersRequest
{
    public required ActionDescribeDbClustersRequest Body { get; init; }
}
