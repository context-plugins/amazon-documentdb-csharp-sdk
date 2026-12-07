using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the ModifyDbInstance operation.
/// </summary>
public sealed record ModifyDbInstanceRequest
{
    public required ActionModifyDbInstanceRequest Body { get; init; }
}
