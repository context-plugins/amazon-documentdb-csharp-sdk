using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbSubnetGroupApi;

/// <summary>
/// The inputs of the DescribeDbSubnetGroups operation.
/// </summary>
public sealed record DescribeDbSubnetGroupsRequest
{
    public required ActionDescribeDbSubnetGroupsRequest Body { get; init; }
}
