using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEngineDefaultClusterParameters operation.
/// </summary>
public sealed record DescribeEngineDefaultClusterParametersRequest
{
    public required ActionDescribeEngineDefaultClusterParametersRequest Body { get; init; }
}
