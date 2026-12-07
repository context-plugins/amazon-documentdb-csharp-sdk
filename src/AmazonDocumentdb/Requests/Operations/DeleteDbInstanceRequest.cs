using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DeleteDbInstance operation.
/// </summary>
public sealed record DeleteDbInstanceRequest
{
    public required ActionDeleteDbInstanceRequest Body { get; init; }
}
