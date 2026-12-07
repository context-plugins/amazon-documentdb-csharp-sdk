using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeOrderableDbInstanceOptions operation.
/// </summary>
public sealed record DescribeOrderableDbInstanceOptionsRequest
{
    public required ActionDescribeOrderableDbInstanceOptionsRequest Body { get; init; }
}
