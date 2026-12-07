using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.AmazonDocumentdbApi;

/// <summary>
/// The inputs of the DescribeDbInstances operation.
/// </summary>
public sealed record DescribeDbInstancesRequest
{
    public required ActionDescribeDbInstancesRequest Body { get; init; }
}
