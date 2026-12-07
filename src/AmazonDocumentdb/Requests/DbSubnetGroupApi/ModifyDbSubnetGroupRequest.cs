using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbSubnetGroupApi;

/// <summary>
/// The inputs of the ModifyDbSubnetGroup operation.
/// </summary>
public sealed record ModifyDbSubnetGroupRequest
{
    public required ActionModifyDbSubnetGroupRequest Body { get; init; }
}
