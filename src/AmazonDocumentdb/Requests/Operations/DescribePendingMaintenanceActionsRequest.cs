using AmazonDocumentdb.Models;

namespace AmazonDocumentdb.Requests.Operations;

/// <summary>
/// The inputs of the DescribePendingMaintenanceActions operation.
/// </summary>
public sealed record DescribePendingMaintenanceActionsRequest
{
    public required ActionDescribePendingMaintenanceActionsRequest Body { get; init; }
}
