using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeServerlessV2PlatformVersions operation.
/// </summary>
public sealed record DescribeServerlessV2PlatformVersionsRequest
{
    public required ActionDescribeServerlessV2PlatformVersionsRequest Body { get; init; }
}
