using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.DbSubnetGroupApi;

/// <summary>
/// The inputs of the CreateDbSubnetGroup operation.
/// </summary>
public sealed record CreateDbSubnetGroupRequest
{
    public required ActionCreateDbSubnetGroupRequest Body { get; init; }
}
