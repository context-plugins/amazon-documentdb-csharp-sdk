using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEventCategories operation.
/// </summary>
public sealed record DescribeEventCategoriesRequest
{
    public required ActionDescribeEventCategoriesRequest Body { get; init; }
}
