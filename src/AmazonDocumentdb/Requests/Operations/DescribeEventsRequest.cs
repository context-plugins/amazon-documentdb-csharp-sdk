using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEvents operation.
/// </summary>
public sealed record DescribeEventsRequest
{
    public required ActionDescribeEventsRequest Body { get; init; }
}
