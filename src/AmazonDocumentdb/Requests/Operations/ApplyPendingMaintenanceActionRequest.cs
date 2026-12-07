using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the ApplyPendingMaintenanceAction operation.
/// </summary>
public sealed record ApplyPendingMaintenanceActionRequest
{
    public required ActionApplyPendingMaintenanceActionRequest Body { get; init; }
}
