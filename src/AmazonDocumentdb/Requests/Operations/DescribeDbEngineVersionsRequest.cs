using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDbEngineVersions operation.
/// </summary>
public sealed record DescribeDbEngineVersionsRequest
{
    public required ActionDescribeDbEngineVersionsRequest Body { get; init; }
}
