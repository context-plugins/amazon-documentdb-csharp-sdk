using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the RebootDbInstance operation.
/// </summary>
public sealed record RebootDbInstanceRequest
{
    public required ActionRebootDbInstanceRequest Body { get; init; }
}
