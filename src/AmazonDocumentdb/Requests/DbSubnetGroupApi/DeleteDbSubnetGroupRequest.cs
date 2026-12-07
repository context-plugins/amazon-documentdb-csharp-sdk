using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbSubnetGroupApi;

/// <summary>
/// The inputs of the DeleteDbSubnetGroup operation.
/// </summary>
public sealed record DeleteDbSubnetGroupRequest
{
    public required ActionDeleteDbSubnetGroupRequest Body { get; init; }
}
