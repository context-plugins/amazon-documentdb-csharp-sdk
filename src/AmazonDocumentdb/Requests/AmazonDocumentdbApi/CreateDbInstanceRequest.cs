using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.AmazonDocumentdbApi;

/// <summary>
/// The inputs of the CreateDbInstance operation.
/// </summary>
public sealed record CreateDbInstanceRequest
{
    public required ActionCreateDbInstanceRequest Body { get; init; }
}
