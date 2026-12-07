using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDbClusterParameters operation.
/// </summary>
public sealed record DescribeDbClusterParametersRequest
{
    public required ActionDescribeDbClusterParametersRequest Body { get; init; }
}
