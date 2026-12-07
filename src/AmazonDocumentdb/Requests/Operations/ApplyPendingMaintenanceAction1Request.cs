using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the ApplyPendingMaintenanceAction1 operation.
/// </summary>
public sealed record ApplyPendingMaintenanceAction1Request
{
    public PendingActionRequest? Body { get; init; }
}
